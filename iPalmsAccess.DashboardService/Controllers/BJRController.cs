using Azure;
using iPalmsAccess.DashboardService.Models;
using iPalmsAccess.DashboardService.Services;
using iPalmsAccess.Entity.AM.Models;
using iPalmsAccess.Shared.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using iPalmsAccess.Shared.Models;
using iPalmsAccess.Shared.Services;
using iPalmsAccess.Shared.ViewModel;

namespace iPalmsAccess.DashboardService.Controllers
{
    //[EnableCors("_myAllowSpecificOrigins")]
    [Route("api/dashboard/[controller]")]
    [ApiController]
    [Authorize]
    public class BJRController : ControllerBase
    {
        private readonly BJRService _service;
        private readonly ILogger<BJRController> _logger;

        public BJRController(BJRService service, ILogger<BJRController> logger)
        {
            _service = service;
            _logger = logger;
        }

        [HttpGet("getfactblockbjrsum")]
        public async Task<ActionResult<ApiResponse<BJRModel>>> GetFactBlockBJRSum([FromQuery] string? UnitId,[FromQuery] DateTime? Date)
        {
            try
            {
                var token = GetBearerToken();
                var decodedToken = JwtTokenRepository.DecodeToken(token);
                var result = await _service.GetFactBlockBjrSumAsync(UnitId, Date, decodedToken.UserName);
                return Ok(new ApiResponse<List<BJRModel>>
                {
                    Success = true,
                    Message = "Success",
                    Data = result
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex);
            }
        }
        private string GetBearerToken()
        {
            try
            {
                var headers = Request.Headers;
                var token = headers["Authorization"].ToArray()[0];
                if (token.StartsWith("bearer ", StringComparison.OrdinalIgnoreCase))
                    token = token.Substring(7);
                else
                    token = string.Empty;
                return token;
            }
            catch { return string.Empty; }
        }
    }
}
