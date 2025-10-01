using LiteDB;

namespace iPalmsAccess.AuthService.Models
{
    public class UserSession
    {


        [BsonId]
        public string JwtToken { get; set; } = ""; // JWT unique ID (jti claim)
        public string UserName { get; set; } = "";
        public string RefreshToken { get; set; } = "";
        public DateTime IssuedAt { get; set; }

        public int LifeTimeInSeconds { get; set; } = 0;

        public string DeviceId { get; set; } = "";
        public bool IsActive { get; set; }

       
        public DateTime ExpiresAt {  get; set; }
        [BsonIgnore]
        public bool IsExpired => DateTime.UtcNow > ExpiresAt;
    }
}
