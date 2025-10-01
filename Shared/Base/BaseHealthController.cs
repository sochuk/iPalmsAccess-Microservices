using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace iPalmsAccess.Shared.Base
{
    /// <summary>  
    /// Health check controller for microservice
    /// Provides comprehensive health monitoring endpoints
    /// </summary>
    [ApiController]
    
    public abstract class BaseHealthController : ControllerBase
    {
        private readonly ILogger<BaseHealthController> _logger;
        private readonly string _serviceName;
        private readonly string _mainApi;
        public BaseHealthController(ILogger<BaseHealthController> logger, string serviceName, string mainApi)
        {
            _logger = logger;
            _serviceName = serviceName;
            _mainApi = mainApi;
        }

        /// <summary>  
        /// Basic health check endpoint
        /// </summary>
        [HttpGet]
        public IActionResult Get()
        {
            try
            {
                var healthStatus = new
                {
                    Status = "Healthy",
                    Service = _serviceName,
                    Timestamp = DateTime.UtcNow,
                    Version = Assembly.GetExecutingAssembly().GetName().Version?.ToString() ?? "1.0.0",
                    Environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Development",
                    MachineName = Environment.MachineName,
                    ProcessId = Environment.ProcessId,
                    WorkingSet = GC.GetTotalMemory(false),
                    Uptime = DateTime.UtcNow.Subtract(System.Diagnostics.Process.GetCurrentProcess().StartTime.ToUniversalTime()).ToString(@"dd\.hh\:mm\:ss")
                };

                _logger.LogInformation("Health check requested - Status: Healthy");
                return Ok(healthStatus);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Health check failed");
                return StatusCode(500, new
                {
                    Status = "Unhealthy",
                    Service = _serviceName,
                    Timestamp = DateTime.UtcNow,
                    Error = ex.Message
                });
            }
        }

        /// <summary>  
        /// Detailed health check with comprehensive system information
        /// </summary>
        [HttpGet("detailed")]
        public IActionResult GetDetailed()
        {
            try
            {
                var detailedStatus = new
                {
                    Status = "Healthy",
                    Service = _serviceName,
                    Timestamp = DateTime.UtcNow,
                    Version = Assembly.GetExecutingAssembly().GetName().Version?.ToString() ?? "1.0.0",
                    Environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Development",
                    MachineName = Environment.MachineName,
                    ProcessId = Environment.ProcessId,
                    
                    // Memory Information
                    Memory = new
                    {
                        WorkingSet = GC.GetTotalMemory(false),
                        Gen0Collections = GC.CollectionCount(0),
                        Gen1Collections = GC.CollectionCount(1),
                        Gen2Collections = GC.CollectionCount(2)
                    },

                    // Process Information
                    Process = new
                    {
                        StartTime = System.Diagnostics.Process.GetCurrentProcess().StartTime.ToUniversalTime(),
                        Uptime = DateTime.UtcNow.Subtract(System.Diagnostics.Process.GetCurrentProcess().StartTime.ToUniversalTime()).ToString(@"dd\.hh\:mm\:ss"),
                        ThreadCount = System.Diagnostics.Process.GetCurrentProcess().Threads.Count,
                        HandleCount = System.Diagnostics.Process.GetCurrentProcess().HandleCount
                    },

                    // Application Information
                    Application = new
                    {
                        Name = _serviceName,
                        Version = Assembly.GetExecutingAssembly().GetName().Version?.ToString() ?? "1.0.0",
                        Runtime = System.Runtime.InteropServices.RuntimeInformation.FrameworkDescription,
                        Architecture = System.Runtime.InteropServices.RuntimeInformation.OSArchitecture.ToString(),
                        OS = System.Runtime.InteropServices.RuntimeInformation.OSDescription
                    },

                    // Configuration
                    Configuration = new
                    {
                        Environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Development",
                        Urls = Environment.GetEnvironmentVariable("ASPNETCORE_URLS") ?? "http://localhost:5300"
                    },

                    // Service Dependencies
                    Dependencies = new
                    {
                        Database = new
                        {
                            Status = "Connected", // TODO: Implement actual database check
                            Provider = "SQL Server",
                            Server = "10.99.14.89"
                        },
                        ApiGateway = new
                        {
                            Status = "Available",
                            Endpoint = "http://localhost:5000"
                        }
                    }
                };

                _logger.LogInformation("Detailed health check requested - Status: Healthy");
                return Ok(detailedStatus);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Detailed health check failed");
                return StatusCode(500, new
                {
                    Status = "Unhealthy",
                    Service = _serviceName,
                    Timestamp = DateTime.UtcNow,
                    Error = ex.Message
                });
            }
        }

        /// <summary>  
        /// Readiness check for deployment verification
        /// </summary>
        [HttpGet("readiness")]
        public IActionResult GetReadiness()
        {
            try
            {
                // Check if service is ready to handle requests
                // This should include database connectivity, external service checks, etc.
                
                var readinessStatus = new
                {
                    Status = "Ready",
                    Service = _serviceName,
                    Timestamp = DateTime.UtcNow,
                    Ready = true,
                    Checks = new
                    {
                        ApplicationReady = true,
                        DatabaseReady = true, // TODO: Implement actual database connectivity check
                        ConfigurationReady = true,
                        DependenciesReady = true // TODO: Check external service dependencies
                    }
                };

                _logger.LogInformation("Readiness check requested - Status: Ready");
                return Ok(readinessStatus);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Readiness check failed");
                return StatusCode(503, new
                {
                    Status = "Not Ready",
                    Service = _serviceName,
                    Timestamp = DateTime.UtcNow,
                    Ready = false,
                    Error = ex.Message
                });
            }
        }

        /// <summary>  
        /// Liveness check for monitoring and service health
        /// </summary>
        [HttpGet("liveness")]
        public IActionResult GetLiveness()
        {
            try
            {
                var livenessStatus = new
                {
                    Status = "Alive",
                    Service = _serviceName,
                    Timestamp = DateTime.UtcNow,
                    Alive = true,
                    ProcessId = Environment.ProcessId,
                    Uptime = DateTime.UtcNow.Subtract(System.Diagnostics.Process.GetCurrentProcess().StartTime.ToUniversalTime()).ToString(@"dd\.hh\:mm\:ss")
                };
                _logger.LogInformation("Liveness check requested - Status: Alive");
                return Ok(livenessStatus);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Liveness check failed");
                return StatusCode(500, new
                {
                    Status = "Dead",
                    Service = _serviceName,
                    Timestamp = DateTime.UtcNow,
                    Alive = false,
                    Error = ex.Message
                });
            }
        }

        /// <summary>  
        /// Service status endpoint with comprehensive information
        /// </summary>
        [HttpGet("status")]
        public IActionResult GetStatus()
        {
            try
            {
                var process = System.Diagnostics.Process.GetCurrentProcess();
                var statusResponse = new
                {
                    Service = _serviceName,
                    Version = "1.0.0",
                    Status = "Running",
                    Environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Development",
                    Timestamp = DateTime.UtcNow,
                    Uptime = DateTime.UtcNow.Subtract(process.StartTime.ToUniversalTime()).ToString(@"dd\.hh\:mm\:ss"),
                    ProcessId = Environment.ProcessId,
                    MachineName = Environment.MachineName,
                    WorkingSet = Environment.WorkingSet,
                    Architecture = new
                    {
                        Framework = System.Runtime.InteropServices.RuntimeInformation.FrameworkDescription,
                        OSArchitecture = System.Runtime.InteropServices.RuntimeInformation.OSArchitecture.ToString(),
                        ProcessArchitecture = System.Runtime.InteropServices.RuntimeInformation.ProcessArchitecture.ToString(),
                        OS = System.Runtime.InteropServices.RuntimeInformation.OSDescription
                    },
                    Threading = new
                    {
                        ThreadCount = process.Threads.Count,
                        ThreadPoolWorkerThreads = ThreadPool.ThreadCount,
                        ThreadPoolCompletionPortThreads = ThreadPool.CompletedWorkItemCount
                    },
                    Endpoints = new
                    {
                        Health = $"/api/{_mainApi}/health",
                        DetailedHealth = $"api/{_mainApi}/health/detailed",
                        Readiness = $"/api/{_mainApi}/health/readiness",
                        Liveness = $"/api/{_mainApi}/health/liveness",
                        Status = $"/api/{_mainApi}/health/status",
                        Swagger = "/swagger"
                    }
                };

                _logger.LogInformation("Status check requested - Service: Running");
                return Ok(statusResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Status check failed");
                return StatusCode(500, new
                {
                    Service = _serviceName,
                    Status = "Error",
                    Timestamp = DateTime.UtcNow,
                    Error = ex.Message
                });
            }
        }
    }
}
