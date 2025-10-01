using LiteDB;

namespace iPalmsAccess.AuthService.Models
{
    public class ResetPasswordSession
    {

        [BsonId]
        public string RequestId { get; set; } = ""; // 
        public string UserName { get; set; } = "";
        public DateTime IssuedAt { get; set; }
        public int LifeTimeInSeconds { get; set; } = 0;
        public bool IsActive { get; set; }

       
        public DateTime ExpiresAt { get; set; }
        [BsonIgnore]
        public bool IsExpired => DateTime.UtcNow > ExpiresAt;
    }
}
