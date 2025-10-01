using iPalmsAccess.Shared.Base;
using Microsoft.AspNetCore.Mvc;
using System.Reflection;

namespace iPalmsAccess.AuthService.Controllers
{
    /// <summary>  
    /// Health check controller for AuthService microservice
    /// Provides comprehensive health monitoring endpoints
    /// </summary>
    [ApiController]
    [Route("api/auth/[controller]")]
    public class HealthController : BaseHealthController
    {
        private readonly ILogger<HealthController> _logger;

        public HealthController(ILogger<HealthController> logger):base(logger, "iPalmsAccess AuthService","auth")
        {
            _logger = logger;
        }
    }
}
