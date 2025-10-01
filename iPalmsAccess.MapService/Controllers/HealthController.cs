using iPalmsAccess.Shared.Base;
using Microsoft.AspNetCore.Mvc;
using System.Reflection;

namespace iPalmsAccess.MapService.Controllers
{
    /// <summary>  
    /// Health check controller for MapService microservice
    /// Provides comprehensive health monitoring endpoints
    /// </summary>
    [ApiController]
    [Route("api/map/[controller]")]
    public class HealthController : BaseHealthController
    {
        private readonly ILogger<HealthController> _logger;

        public HealthController(ILogger<HealthController> logger):base(logger, "iPalmsAccess MapService","map")
        {
            _logger = logger;
        }

    }
}
