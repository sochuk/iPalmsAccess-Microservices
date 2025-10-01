using iPalmsAccess.AuthService.Models;
using iPalmsAccess.AuthService.Services;
using iPalmsAccess.Entity.AM.Models;
using iPalmsAccess.Entity.Context;
using iPalmsAccess.Shared.Models;
using iPalmsAccess.Shared.Services;
using iPalmsAccess.Shared.ViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RTools_NTS.Util;
using System.Security.Claims;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Model;

namespace iPalmsAccess.AuthService.Controllers
{
    /// <summary>  
    /// Authentication controller for iPalmsAccess AuthService
    /// Handles user authentication, authorization, and token management
    /// </summary>
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly AuthenticationService _authenticationService;
        private readonly AuthorizationService _authorizationService;
        private readonly ILogger<AuthController> _logger;

        public AuthController(
            AuthenticationService authenticationService,
            AuthorizationService authorizationService,
            ILogger<AuthController> logger)
        {
            _authenticationService = authenticationService;
            _authorizationService = authorizationService;
            _logger = logger;
        }

        /// <summary>  
        /// User login endpoint
        /// </summary>
        [AllowAnonymous]
        [HttpPost("authenticate")]
        public async Task<ActionResult<ApiResponse<TokenResponse>>> Login([FromBody] LoginRequest request, [FromServices] PMSContextEstate contextEstate)
        {
            try
            {
                _logger.LogInformation("Authentication attempt for user: {Username}", request.Username);

                var response = await _authenticationService.LoginAsync(request.Username, request.Password,  contextEstate);

                _logger.LogInformation("Authentication successful for user: {Username}", request.Username);

                return Ok(new ApiResponse<TokenResponse>
                {
                    Success = true,
                    Message = "Authentication successful",
                    Data = new TokenResponse{Token = response.Token,RefreshToken=response.RefreshToken} 
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                _logger.LogWarning("Authentication failed for user: {Username} - {Error}", request.Username, ex.Message);
                return Unauthorized(new ApiResponse<AuthenticationResponse>
                {
                    Success = false,
                    Message = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Authentication error for user: {Username}", request.Username);
                return StatusCode(500, new ApiResponse<AuthenticationResponse>
                {
                    Success = false,
                    Message = ex.Message
                });
            }
        }

        [AllowAnonymous]
        [HttpPost("authenticate2")]
        public async Task<ActionResult<ApiResponse<AuthenticationResponse>>> Authenticate2([FromBody] LoginRequest request, [FromServices] PMSContextEstate contextEstate)
        {
            try
            {
                var response = await _authenticationService.LoginAsync(request.Username, request.Password, contextEstate);

                return Ok(new ApiResponse<AuthenticationResponse>
                {
                    Success = true,
                    Message = "Authentication successful",
                    Data = response
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new ApiResponse<AuthenticationResponse>
                {
                    Success = false,
                    Message = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Authentication2 failed for user: {Username}", request.Username);
                return StatusCode(500, new ApiResponse<AuthenticationResponse>
                {
                    Success = false,
                    Message = ex.Message
                });
            }
        }

        [AllowAnonymous]
        [HttpPost("mobileauthenticate")]
        public async Task<ActionResult<ApiResponse<string>>> MobileAuthenticate([FromBody] LoginRequest request, [FromServices] PMSContextEstate contextEstate)
        {
            try
            {
                if (string.IsNullOrEmpty(request.DeviceID))
                {
                    return BadRequest(new ApiResponse<string>
                    {
                        Success = false,
                        Message = "Device ID is required for mobile authentication"
                    });
                }

                var response = await _authenticationService.MobileLoginAsync(request.Username, request.Password, request.DeviceID,  contextEstate);
                return Ok(new ApiResponse<string>
                {
                    Success = true,
                    Message = "Mobile authentication successful",
                    Data = response.Token
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new ApiResponse<string>
                {
                    Success = false,
                    Message = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Mobile authentication failed for user: {Username}", request.Username);
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = ex.Message
                });
            }
        }

        [AllowAnonymous]
        [HttpPost("mobileauthenticate2")]
        public async Task<ActionResult<ApiResponse<AuthenticationResponse>>> MobileAuthenticate2([FromBody] LoginRequest request, [FromServices] PMSContextEstate contextEstate)
        {
            try
            {
                if (string.IsNullOrEmpty(request.DeviceID))
                {
                    return BadRequest(new ApiResponse<AuthenticationResponse>
                    {
                        Success = false,
                        Message = "Device ID is required for mobile authentication"
                    });
                }

                var response = await _authenticationService.MobileLoginAsync(request.Username, request.Password, request.DeviceID, contextEstate);

                // Get user access and authorization data

                response.UserAccess = await _authorizationService.GetAuthorizedMenuAsync(request.Username, request.ApplicationId, "", new List<string>());

                response.Divisions = await _authorizationService.GetAuthorizedDivisionsAsync(request.Username, "", "");
                response.Units = await _authorizationService.GetAuthorizedUnitsAsync(request.Username, "");

                return Ok(new ApiResponse<AuthenticationResponse>
                {
                    Success = true,
                    Message = "Mobile authentication successful",
                    Data = response
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new ApiResponse<AuthenticationResponse>
                {
                    Success = false,
                    Message = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Mobile authentication2 failed for user: {Username}", request.Username);
                return StatusCode(500, new ApiResponse<AuthenticationResponse>
                {
                    Success = false,
                    Message = ex.Message
                });
            }
        }

        [Authorize]        
        [HttpGet("extendtoken")]
        public async Task<ActionResult<ApiResponse<TokenResponse>>> ExtendToken([FromQuery]string refreshToken)
        {
            try
            {
                var token = GetBearerToken();
                var userSession = await _authenticationService.ExtendSessionAsync(token, refreshToken);
                if (userSession == null)
                {
                    return Unauthorized(new ApiResponse<string>
                    {
                        Success = false,
                        Message = "Token validation failed"
                    });
                }

                return Ok(new ApiResponse<TokenResponse>
                {

                    Success = true,
                    Message = "New token is generated",
                    Data = new TokenResponse
                    {
                        Token = userSession.JwtToken,
                        RefreshToken = userSession.RefreshToken
                    }
                }); ;
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new ApiResponse<string>
                {
                    Success = false,
                    Message = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Token validation failed");
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = ex.Message
                });
            }
        }

        [Authorize]
        [HttpGet("logout")]
        public async Task<ActionResult<ApiResponse<bool>>> Logout()
        {
            try
            {
                var success = await _authenticationService.LogoutAsync(GetBearerToken());
                return Ok(new ApiResponse<bool>
                {
                    Success = success,
                    Message = success ? "Logout successful" : "Logout failed",
                    Data = success
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Logout failed");
                return StatusCode(500, new ApiResponse<bool>
                {
                    Success = false,
                    Message = ex.Message
                });
            }
        }

        [Authorize]
        [HttpPost("changepassword")]
        public async Task<ActionResult<ApiResponse<TokenResponse>>> ChangePassword([FromBody] ChangePasswordRequest request)
        {
            try
            {
              
                var response = await _authenticationService.ChangePasswordAsync(GetBearerToken(), request.OldPassword, request.NewPassword);
                return Ok(new ApiResponse<TokenResponse>
                {
                    Success = true,
                    Message = "Password changed successfully",
                    Data = new TokenResponse { Token = response.JwtToken,RefreshToken=response.RefreshToken}
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new ApiResponse<string>
                {
                    Success = false,
                    Message = ex.Message,
                  

                }); ;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Password change failed");
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = ex.Message
                    
                });
            }
        }

        [HttpGet("resetpasswordrequest")]
        public async Task<ActionResult<ApiResponse<bool>>> ResetPasswordRequest([FromQuery] string username)
        {
            try
            {
                var success = await _authenticationService.ResetPasswordRequestAsync(username);
                return Ok(new ApiResponse<bool>
                {
                    Success = success,
                    Message = success ? "Password reset request sent" : "Password reset request failed",
                    Data = success
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new ApiResponse<bool>
                {
                    Success = false,
                    Message = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Password reset request failed for: {Username}", username);
                return StatusCode(500, new ApiResponse<bool>
                {
                    Success = false,
                    Message = ex.Message
                });
            }
        }

        [HttpPost("resetpassword")]
        public async Task<ActionResult<ApiResponse<bool>>> ResetPassword([FromBody] ResetPasswordRequest request)
        {
            try
            {
                var success = await _authenticationService.ResetPasswordAsync(request.Token, request.NewPassword);
                return Ok(new ApiResponse<bool>
                {
                    Success = success,
                    Message = success ? "Password reset successful" : "Password reset failed",
                    Data = success
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new ApiResponse<bool>
                {
                    Success = false,
                    Message = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Password reset failed");
                return StatusCode(500, new ApiResponse<bool>
                {
                    Success = false,
                    Message = ex.Message
                });
            }
        }

        [Authorize]
        [HttpGet("getuserinfo")]
        public async Task<ActionResult<ApiResponse<VAMUSER>>> GetUserInfo()
        {
            try
            {
                var identity = User.Identity as ClaimsIdentity;
                var username = identity?.FindFirst("user")?.Value ?? "";
                var currentUser = await _authenticationService.GetUserInfoAsync(username);

                if (currentUser != null)
                    currentUser.PASSWORD = "******";

                if (currentUser == null)
                {
                    return NotFound(new ApiResponse<VAMUSER>
                    {
                        Success = false,
                        Message = "User not found"
                    });
                }

                return Ok(new ApiResponse<VAMUSER>
                {
                    Success = true,
                    Message = "User info retrieved successfully",
                    Data = currentUser
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Get user info failed");
                return StatusCode(500, new ApiResponse<VAMUSER>
                {
                    Success = false,
                    Message = ex.Message
                });
            }
        }

        [AllowAnonymous]
        [HttpGet("cleardevice")]
        public async Task<ActionResult<ApiResponse<bool>>> ClearDevice([FromQuery] string username="", [FromQuery] string deviceId = "")
        {
            try
            {
                var success = await _authenticationService.ClearUserDeviceAsync(username, deviceId);
                return Ok(new ApiResponse<bool>
                {
                    Success = success,
                    Message = success ? "Device cleared successfully" : "Device clear failed",
                    Data = success
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Clear device failed for user: {Username}, device: {DeviceId}", username, deviceId);
                return StatusCode(500, new ApiResponse<bool>
                {
                    Success = false,
                    Message = ex.Message
                });
            }
        }


        [HttpGet]
        [HttpPost]
        [Route("getunitstructures")]
        public async Task<IActionResult> GetUnitStructuresAsync([FromQuery] string unitId="")
        {
            try
            {
                var token = GetBearerToken();
                var decodedToken = JwtTokenRepository.DecodeToken(token);
                var result = await _authorizationService.GetAuthorizedUnitStructuresByUserNameAsync(decodedToken.UserName, unitId);
                return Ok(result);
            }
            catch(Exception ex)
            {
                return StatusCode(500,ex);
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