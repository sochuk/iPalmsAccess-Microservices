using Microsoft.AspNetCore.Mvc;
using iPalmsAccess.ApiGateway.Services;
using System.Reflection;
using iPalmsAccess.Shared.Base;

namespace iPalmsAccess.ApiGateway.Controllers
{
    /// <summary>  
    /// Health check controller for ApiGateway
    /// Provides comprehensive health monitoring for the API Gateway and its downstream services
    /// </summary>
    [ApiController]
    [Route("api/gateway/[controller]")]
    public class HealthController : BaseHealthController
    {
       private readonly ILogger<HealthController> _logger;

        public HealthController(ILogger<HealthController> logger):base(logger, "iPalmsAccess ApiGateway", "gateway")
        {
            _logger = logger;
        }
    }
}