using System.Diagnostics;
using System.Text.Json;

namespace iPalmsAccess.ApiGateway.Services
{
    public class HealthCheckService : IHealthCheckService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<HealthCheckService> _logger;
        private readonly IConfiguration _configuration;

        public HealthCheckService(HttpClient httpClient, ILogger<HealthCheckService> logger, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _logger = logger;
            _configuration = configuration;
        }

        public async Task<ServiceHealthStatus> CheckServiceHealthAsync(string serviceName, string serviceUrl)
        {
            var stopwatch = Stopwatch.StartNew();
            var healthStatus = new ServiceHealthStatus
            {
                ServiceName = serviceName,
                CheckedAt = DateTime.UtcNow
            };

            try
            {
                var healthEndpoint = $"{serviceUrl.TrimEnd('/')}/health";
                _logger.LogDebug("Checking health for service {ServiceName} at {Endpoint}", serviceName, healthEndpoint);

                using var response = await _httpClient.GetAsync(healthEndpoint);
                stopwatch.Stop();
                healthStatus.ResponseTime = stopwatch.Elapsed;

                if (response.IsSuccessStatusCode)
                {
                    healthStatus.Status = "Healthy";
                    healthStatus.Message = "Service is responding normally";

                    // Try to parse additional health information
                    try
                    {
                        var content = await response.Content.ReadAsStringAsync();
                        if (!string.IsNullOrEmpty(content))
                        {
                            var healthData = JsonSerializer.Deserialize<Dictionary<string, object>>(content);
                            if (healthData != null)
                            {
                                healthStatus.AdditionalData = healthData;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, "Failed to parse health response from {ServiceName}", serviceName);
                    }
                }
                else
                {
                    healthStatus.Status = "Unhealthy";
                    healthStatus.Message = $"Service returned status code: {response.StatusCode}";
                    _logger.LogWarning("Health check failed for {ServiceName}. Status: {StatusCode}", serviceName, response.StatusCode);
                }
            }
            catch (HttpRequestException ex)
            {
                stopwatch.Stop();
                healthStatus.ResponseTime = stopwatch.Elapsed;
                healthStatus.Status = "Unhealthy";
                healthStatus.Message = $"HTTP request failed: {ex.Message}";
                _logger.LogError(ex, "HTTP request failed during health check for {ServiceName}", serviceName);
            }
            catch (TaskCanceledException ex)
            {
                stopwatch.Stop();
                healthStatus.ResponseTime = stopwatch.Elapsed;
                healthStatus.Status = "Timeout";
                healthStatus.Message = "Health check request timed out";
                _logger.LogError(ex, "Health check timed out for {ServiceName}", serviceName);
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                healthStatus.ResponseTime = stopwatch.Elapsed;
                healthStatus.Status = "Error";
                healthStatus.Message = $"Unexpected error: {ex.Message}";
                _logger.LogError(ex, "Unexpected error during health check for {ServiceName}", serviceName);
            }

            return healthStatus;
        }

        public async Task<Dictionary<string, ServiceHealthStatus>> CheckAllServicesHealthAsync()
        {
            var services = GetConfiguredServices();
            var healthStatuses = new Dictionary<string, ServiceHealthStatus>();

            var tasks = services.Select(async service =>
            {
                var status = await CheckServiceHealthAsync(service.Key, service.Value);
                return new KeyValuePair<string, ServiceHealthStatus>(service.Key, status);
            });

            var results = await Task.WhenAll(tasks);
            
            foreach (var result in results)
            {
                healthStatuses[result.Key] = result.Value;
            }

            return healthStatuses;
        }

        private Dictionary<string, string> GetConfiguredServices()
        {
            var services = new Dictionary<string, string>();
            
            try
            {
                var servicesSection = _configuration.GetSection("Services");
                foreach (var service in servicesSection.GetChildren())
                {
                    var serviceName = service.Key;
                    var serviceUrl = service.Value;
                    
                    if (!string.IsNullOrEmpty(serviceUrl))
                    {
                        services[serviceName] = serviceUrl;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error reading configured services");
            }

            return services;
        }
    }
}