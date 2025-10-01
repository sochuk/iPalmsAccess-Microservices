using iPalmsAccess.AuthService.Models;
using iPalmsAccess.Entity.AM.Models;
using iPalmsAccess.Entity.Context;

namespace iPalmsAccess.AuthService.Services
{
    public interface IAuthenticationService
    {
        Task<AuthenticationResponse> LoginAsync(string username, string password, PMSContext pmsContext);
        Task<AuthenticationResponse> MobileLoginAsync(string username, string password, string deviceId, PMSContext pmsContext);
        Task<UserSession> ExtendSessionAsync(string token, string refreshToken);
        Task<UserSession> ChangePasswordAsync(string token, string oldPassword, string newPassword);
        Task<bool> LogoutAsync(string token);
        Task<bool> ResetPasswordRequestAsync(string userNameOrEmail);
        Task<bool> ResetPasswordAsync(string token, string newPassword);
        Task<VAMUSER> GetUserInfoAsync(string userNameOrEmail);
        Task<bool> ClearUserDeviceAsync(string username, string deviceId);


    }
}