using iPalmsAccess.Shared.Base;
using Microsoft.AspNetCore.Mvc;
using System.Reflection;

namespace iPalmsAccess.WorkshopService.Controllers
{
    /// <summary>  
    /// Health check controller for Workshop microservice
    /// Provides comprehensive health monitoring endpoints
    /// </summary>
    [ApiController]
    [Route("api/workshop/[controller]")]
    public class HealthController : BaseHealthController
    {
        private readonly ILogger<HealthController> _logger;
        public HealthController(ILogger<HealthController> logger) : base(logger, "iPalmsAccess WorkshopService", "workshop")
        {
            _logger = logger;
        }
    }
}
