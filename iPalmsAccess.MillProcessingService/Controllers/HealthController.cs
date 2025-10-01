using iPalmsAccess.Shared.Base;
using Microsoft.AspNetCore.Mvc;
using System.Reflection;

namespace iPalmsAccess.MillProcessingService.Controllers
{
    /// <summary>  
    /// Health check controller for MillProcessing microservice
    /// Provides comprehensive health monitoring endpoints
    /// </summary>
    [ApiController]
    [Route("api/millprocessing/[controller]")]
    public class HealthController : BaseHealthController
    {
        private readonly ILogger<HealthController> _logger;
        public HealthController(ILogger<HealthController> logger) : base(logger, "iPalmsAccess MillProcessingService", "millprocessing")
        {
            _logger = logger;
        }
    }
}
