using Microsoft.AspNetCore.Mvc;
using System.Reflection;
using System.Diagnostics;

namespace iPalmsAccess.ApiGateway.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class GatewayController : ControllerBase
    {
        private readonly ILogger<GatewayController> _logger;
        private readonly IConfiguration _configuration;

        public GatewayController(ILogger<GatewayController> logger, IConfiguration configuration)
        {
            _logger = logger;
            _configuration = configuration;
        }

        [HttpGet("info")]
        public IActionResult GetGatewayInfo()
        {
            var assembly = Assembly.GetExecutingAssembly();
            var version = assembly.GetName().Version?.ToString() ?? "1.0.0";
            
            var info = new
            {
                Service = "iPalmsAccess API Gateway",
                Version = version,
                Status = "Running",
                Timestamp = DateTime.UtcNow,
                Environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Development",
                MachineName = Environment.MachineName,
                ProcessId = Environment.ProcessId,
                Uptime = DateTime.UtcNow - Process.GetCurrentProcess().StartTime,
                Routes = GetConfiguredRoutes()
            };

            return Ok(info);
        }

        [HttpGet("health")]
        public IActionResult GetHealth()
        {
            var health = new
            {
                Status = "Healthy",
                Timestamp = DateTime.UtcNow,
                Checks = new
                {
                    Gateway = "Healthy",
                    Configuration = "Healthy",
                    Memory = GetMemoryUsage()
                }
            };

            return Ok(health);
        }

        [HttpGet("routes")]
        public IActionResult GetRoutes()
        {
            var routes = GetConfiguredRoutes();
            return Ok(new { Routes = routes, Count = routes.Count });
        }

        [HttpGet("metrics")]
        public IActionResult GetMetrics()
        {
            var process = Process.GetCurrentProcess();
            var metrics = new
            {
                Timestamp = DateTime.UtcNow,
                Memory = new
                {
                    WorkingSet = process.WorkingSet64,
                    PrivateMemory = process.PrivateMemorySize64,
                    VirtualMemory = process.VirtualMemorySize64
                },
                Cpu = new
                {
                    TotalProcessorTime = process.TotalProcessorTime,
                    UserProcessorTime = process.UserProcessorTime,
                    PrivilegedProcessorTime = process.PrivilegedProcessorTime
                },
                System = new
                {
                    MachineName = Environment.MachineName,
                    ProcessorCount = Environment.ProcessorCount,
                    OSVersion = Environment.OSVersion.ToString(),
                    Is64BitOperatingSystem = Environment.Is64BitOperatingSystem,
                    Is64BitProcess = Environment.Is64BitProcess
                }
            };

            return Ok(metrics);
        }

        private List<object> GetConfiguredRoutes()
        {
            try
            {
                var ocelotConfig = _configuration.GetSection("Routes");
                var routes = new List<object>();

                foreach (var route in ocelotConfig.GetChildren())
                {
                    routes.Add(new
                    {
                        UpstreamPath = route["UpstreamPathTemplate"],
                        DownstreamPath = route["DownstreamPathTemplate"],
                        Methods = route.GetSection("UpstreamHttpMethod").Get<string[]>(),
                        Host = route.GetSection("DownstreamHostAndPorts:0:Host").Value,
                        Port = route.GetSection("DownstreamHostAndPorts:0:Port").Value
                    });
                }

                return routes;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving configured routess");
                return new List<object>();
            }
        }

        private object GetMemoryUsage()
        {
            var process = Process.GetCurrentProcess();
            return new
            {
                WorkingSetMB = Math.Round(process.WorkingSet64 / 1024.0 / 1024.0, 2),
                PrivateMemoryMB = Math.Round(process.PrivateMemorySize64 / 1024.0 / 1024.0, 2),
                VirtualMemoryMB = Math.Round(process.VirtualMemorySize64 / 1024.0 / 1024.0, 2)
            };
        }
    }
}