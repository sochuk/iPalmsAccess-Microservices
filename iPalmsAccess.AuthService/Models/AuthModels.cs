using iPalmsAccess.Entity.Models;
using iPalmsAccess.Shared.Models;
using System.ComponentModel.DataAnnotations;

namespace iPalmsAccess.AuthService.Models
{
    public class LoginRequest
    {
        [Required]
        public string Username { get; set; } = string.Empty;
        
        [Required]
        public string Password { get; set; } = string.Empty;

        public string ApplicationId { get; set; } = string.Empty;
        
        public string? DeviceID { get; set; }
    }

    public class AuthenticationResponse
    {
        public string Token { get; set; }
        public string RefreshToken { get; set; }

        public string UserID { get; set; }
        public string UserFullName { get; set; }
        public string UserNIK { get; set; }
        public string UserEmail { get; set; }
        public string UserLocID { get; set; }
        public DateTime? ValidFrom { get; set; }
        public DateTime? ValidTo { get; set; }
        public int InvalidLogin { get; set; }
        public bool IsLocked { get; set; }

        public long ServerTime { get; set; }
        public long MustReloginTime { get; set; }

        public long MobileAuthExpirationDays { get; set; }

        public DateTime? LastUpdateDate { get; set; }

        public List<USERACCESS> UserAccess { get; set; }
        public List<VUNIT> Units { get; set; }
        public List<VDIVISI> Divisions { get; set; }

        public string AuthId { get; set; }
        public AuthenticationResponse()
        {
            UserAccess = new List<USERACCESS>();
            Divisions = new List<VDIVISI>();
            Units = new List<VUNIT>();

        }
    }

    public class TokenResponse
    {
        public string Token { get; set; } = string.Empty;
        public string RefreshToken { get; set; } = string.Empty;
    }
    public class PermissionMatrix
    {
        public string UserName { get; set; }
        public string Permission { get; set; }

        public string PermissionDetails { get; set; }

    }

    public class ChangePasswordRequest
    {
        [Required]
        public string OldPassword { get; set; } = string.Empty;
        
        [Required]
        public string NewPassword { get; set; } = string.Empty;
    }

    public class ResetPasswordRequest
    {
        [Required]
        public string Token { get; set; } = string.Empty;
        
        [Required]
        public string NewPassword { get; set; } = string.Empty;
    }
}