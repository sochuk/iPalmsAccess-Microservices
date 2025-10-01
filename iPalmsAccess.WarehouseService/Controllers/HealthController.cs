using iPalmsAccess.Shared.Base;
using Microsoft.AspNetCore.Mvc;
using System.Reflection;

namespace iPalmsAccess.WarehouseService.Controllers
{
    /// <summary>  
    /// Health check controller for Warehouse microservice
    /// Provides comprehensive health monitoring endpoints
    /// </summary>
    [ApiController]
    [Route("api/warehouse/[controller]")]
    public class HealthController : BaseHealthController
    {
        private readonly ILogger<HealthController> _logger;
        public HealthController(ILogger<HealthController> logger) : base(logger, "iPalmsAccess WarehouseService", "warehouse")
        {
            _logger = logger;
        }
    }
}
