using iPalmsAccess.Shared.Base;
using Microsoft.AspNetCore.Mvc;
using System.Reflection;

namespace iPalmsAccess.MasterDataService.Controllers
{
    /// <summary>  
    /// Health check controller for masterdata microservice
    /// Provides comprehensive health monitoring endpoints
    /// </summary>
    [ApiController]
    [Route("api/masterdata/[controller]")]
    public class HealthController : BaseHealthController
    {
        private readonly ILogger<HealthController> _logger;
        public HealthController(ILogger<HealthController> logger) : base(logger, "iPalmsAccess MasterDataService", "masterdata")
        {
            _logger = logger;
        }
    }
}
