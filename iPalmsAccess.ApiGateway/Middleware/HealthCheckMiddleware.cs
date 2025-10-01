using Microsoft.AspNetCore.Http;
using System.Reflection;
using System.Text.Json;

namespace iPalmsAccess.ApiGateway.Middleware
{
    public class HealthCheckMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<HealthCheckMiddleware> _logger;

        public HealthCheckMiddleware(RequestDelegate next, ILogger<HealthCheckMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var path = context.Request.Path.Value?.ToLowerInvariant();

            // Handle health check endpoints before Ocelot
            if (path == "/health" || path == "/health/")
            {
                await HandleHealthCheck(context);
                return;
            }
            
            if (path == "/health/detailed" || path == "/health/detailed/")
            {
                await HandleDetailedHealthCheck(context);
                return;
            }
            
            if (path == "/health/ready" || path == "/health/ready/" || path == "/health/readiness" || path == "/health/readiness/")
            {
                await HandleReadinessCheck(context);
                return;
            }
            
            if (path == "/health/live" || path == "/health/live/" || path == "/health/liveness" || path == "/health/liveness/")
            {
                await HandleLivenessCheck(context);
                return;
            }

            // Continue to next middleware
            await _next(context);
        }

        private async Task HandleHealthCheck(HttpContext context)
        {
            try
            {
                var healthStatus = new
                {
                    Status = "Healthy",
                    Service = "iPalmsAccess ApiGateway",
                    Timestamp = DateTime.UtcNow,
                    Version = Assembly.GetExecutingAssembly().GetName().Version?.ToString() ?? "1.0.0",
                    Environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Development",
                    MachineName = Environment.MachineName,
                    ProcessId = Environment.ProcessId,
                    WorkingSet = GC.GetTotalMemory(false),
                    Uptime = DateTime.UtcNow.Subtract(System.Diagnostics.Process.GetCurrentProcess().StartTime.ToUniversalTime()).ToString(@"dd\.hh\:mm\:ss")
                };

                _logger.LogInformation("Health check requested - Status: Healthy");
                
                context.Response.StatusCode = 200;
                context.Response.ContentType = "application/json";
                
                var json = JsonSerializer.Serialize(healthStatus, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
                await context.Response.WriteAsync(json);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Health check failed");
                
                var errorResponse = new
                {
                    Status = "Unhealthy",
                    Service = "iPalmsAccess ApiGateway",
                    Timestamp = DateTime.UtcNow,
                    Error = ex.Message
                };
                
                context.Response.StatusCode = 500;
                context.Response.ContentType = "application/json";
                
                var json = JsonSerializer.Serialize(errorResponse, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
                await context.Response.WriteAsync(json);
            }
        }

        private async Task HandleDetailedHealthCheck(HttpContext context)
        {
            try
            {
                var detailedStatus = new
                {
                    Status = "Healthy",
                    Service = "iPalmsAccess ApiGateway",
                    Timestamp = DateTime.UtcNow,
                    Version = Assembly.GetExecutingAssembly().GetName().Version?.ToString() ?? "1.0.0",
                    Environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Development",
                    MachineName = Environment.MachineName,
                    ProcessId = Environment.ProcessId,
                    
                    Memory = new
                    {
                        WorkingSet = GC.GetTotalMemory(false),
                        Gen0Collections = GC.CollectionCount(0),
                        Gen1Collections = GC.CollectionCount(1),
                        Gen2Collections = GC.CollectionCount(2)
                    },

                    Process = new
                    {
                        StartTime = System.Diagnostics.Process.GetCurrentProcess().StartTime.ToUniversalTime(),
                        Uptime = DateTime.UtcNow.Subtract(System.Diagnostics.Process.GetCurrentProcess().StartTime.ToUniversalTime()).ToString(@"dd\.hh\:mm\:ss"),
                        ThreadCount = System.Diagnostics.Process.GetCurrentProcess().Threads.Count,
                        HandleCount = System.Diagnostics.Process.GetCurrentProcess().HandleCount
                    },

                    Application = new
                    {
                        Name = "iPalmsAccess ApiGateway",
                        Version = Assembly.GetExecutingAssembly().GetName().Version?.ToString() ?? "1.0.0",
                        Runtime = System.Runtime.InteropServices.RuntimeInformation.FrameworkDescription,
                        Architecture = System.Runtime.InteropServices.RuntimeInformation.ProcessArchitecture.ToString()
                    }
                };

                _logger.LogInformation("Detailed health check requested - Status: Healthy");
                
                context.Response.StatusCode = 200;
                context.Response.ContentType = "application/json";
                
                var json = JsonSerializer.Serialize(detailedStatus, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
                await context.Response.WriteAsync(json);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Detailed health check failed");
                
                var errorResponse = new
                {
                    Status = "Unhealthy",
                    Service = "iPalmsAccess ApiGateway",
                    Timestamp = DateTime.UtcNow,
                    Error = ex.Message
                };
                
                context.Response.StatusCode = 500;
                context.Response.ContentType = "application/json";
                
                var json = JsonSerializer.Serialize(errorResponse, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
                await context.Response.WriteAsync(json);
            }
        }

        private async Task HandleReadinessCheck(HttpContext context)
        {
            var readinessStatus = new
            {
                Status = "Ready",
                Service = "iPalmsAccess ApiGateway",
                Timestamp = DateTime.UtcNow,
                Ready = true
            };

            _logger.LogInformation("Readiness check requested - Status: Ready");
            
            context.Response.StatusCode = 200;
            context.Response.ContentType = "application/json";
            
            var json = JsonSerializer.Serialize(readinessStatus, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
            await context.Response.WriteAsync(json);
        }

        private async Task HandleLivenessCheck(HttpContext context)
        {
            var livenessStatus = new
            {
                Status = "Live",
                Service = "iPalmsAccess ApiGateway",
                Timestamp = DateTime.UtcNow,
                Live = true
            };

            _logger.LogInformation("Liveness check requested - Status: Live");
            
            context.Response.StatusCode = 200;
            context.Response.ContentType = "application/json";
            
            var json = JsonSerializer.Serialize(livenessStatus, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
            await context.Response.WriteAsync(json);
        }
    }
}
