using iPalmsAccess.Shared.Base;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace iPalmsAccess.DashboardService.Controllers
{
    [ApiController]
    [Route("api/dashboard/[controller]")]
    public class HealthController : BaseHealthController
    {
        private readonly ILogger<HealthController> _logger;
        public HealthController(ILogger<HealthController> logger) : base(logger, "iPalmsAccess DashboardService", "dashboard")
        {

        }
    }
}
