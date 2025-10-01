using iPalmsAccess.Shared.Base;
using Microsoft.AspNetCore.Mvc;
using System.Reflection;

namespace iPalmsAccess.LedgerService.Controllers
{
    /// <summary>  
    /// Health check controller for Ledger microservice
    /// Provides comprehensive health monitoring endpoints
    /// </summary>
    [ApiController]
    [Route("api/ledger/[controller]")]
    public class HealthController : BaseHealthController
    {
        private readonly ILogger<HealthController> _logger;
        public HealthController(ILogger<HealthController> logger) : base(logger, "iPalmsAccess LedgerService", "ledger")
        {
            _logger = logger;
        }
    }
}
