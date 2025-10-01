using iPalmsAccess.AuthService.Models;
using iPalmsAccess.Entity.AM.Models;
using iPalmsAccess.Shared.Services;
using LiteDB;
using Microsoft.EntityFrameworkCore.ChangeTracking.Internal;

namespace iPalmsAccess.AuthService.Services
{
    public class UserSessionService: IDisposable
    {
        private readonly LiteDatabase _db;
        private readonly ILiteCollection<UserSession> _sessions;
        private readonly ILiteCollection<ResetPasswordSession> _resetPasswordSessions;
        private readonly ILogger<UserSessionService> _logger;
        private readonly Timer _cleanupTimer;

        public UserSessionService(ILogger<UserSessionService> logger, IConfiguration configuration)
        {
            _logger = logger;
            _db = new LiteDatabase(":memory:");
            _sessions = _db.GetCollection<UserSession>("user_sessions");
            
            _sessions.EnsureIndex(x => x.JwtToken);
            _sessions.EnsureIndex(x => x.UserName);
            _sessions.EnsureIndex(x => x.RefreshToken);

            _resetPasswordSessions = _db.GetCollection<ResetPasswordSession>("reset_password_sessions");
            _resetPasswordSessions.EnsureIndex(x => x.RequestId);

            // Timer untuk pembersihan session expired
            var cleanupInterval = TimeSpan.FromMinutes(
                configuration.GetValue<int>("SessionCleanup:IntervalMinutes", 30));
            _cleanupTimer = new Timer(CleanupExpiredSessions, null, cleanupInterval, cleanupInterval);

            _logger.LogInformation("User Session Service initialized");

        }

       
        public ResetPasswordSession NewResetPasswordSession(string userName)
        {
            
            int lifeTime = (int)JwtTokenRepository.LIFETIMESESSIONMINUTES * 60;
            var newSession = new ResetPasswordSession
            {
                RequestId = Guid.NewGuid().ToString(),
                UserName = userName,
                IssuedAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddSeconds(lifeTime),
                LifeTimeInSeconds = lifeTime,
                IsActive = true
            };
            _resetPasswordSessions.Insert(newSession);
            return newSession;

        }


        //New Login Session
        public UserSession NewLoginSession(string userName,string password,string fullName, string deviceId)
        {
            string jwtToken = JwtTokenRepository.GenerateToken(userName, password, fullName, false, false, string.Empty, deviceId);            
            return RegisterSession(jwtToken,userName);
        }

        public Task<UserSession> NewLoginSessionAsync(string userName, string password, string fullName, string deviceId)
        {
            string jwtToken = JwtTokenRepository.GenerateToken(userName, password, fullName, false, false, string.Empty, deviceId);
            return Task.FromResult(NewLoginSession(userName,password,fullName,deviceId));
        }
        public UserSession RegisterSession(string jwtToken, string userName)
        {
            int lifeTime = (int)JwtTokenRepository.LIFETIMESESSIONMINUTES * 60;
            var newSession = new UserSession
            {
                JwtToken = jwtToken,
                UserName = userName,
                RefreshToken = Guid.NewGuid().ToString(),
                IssuedAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddSeconds(lifeTime),
                LifeTimeInSeconds = lifeTime,
                IsActive = true
            };
            _sessions.Insert(newSession);
            return newSession;

        }

        // Validasi token
        public bool IsTokenValid(string jwtToken)
        {
            var session = _sessions.FindOne(x => x.JwtToken == jwtToken);
            return session != null && session.IsActive && !session.IsExpired;
        }

        public Task<bool> IsTokenValiddAsync(string jwtToken)
        {
           return Task.FromResult(IsTokenValid(jwtToken));
        }

        public UserSession? GetUserSession(string jwtToken)
        {
            var session = _sessions.FindOne(x => x.JwtToken == jwtToken);

            if (session != null && session.IsActive && !session.IsExpired) return session;
            return null;
        }
        public Task<UserSession?> GetUserSessionAsync(string jwtToken)
        {
            return Task.FromResult(GetUserSession(jwtToken));
        }
        public ResetPasswordSession? ValidateResetPasswordToken(string requestId)
        {
            var session = _resetPasswordSessions.FindOne(x => x.RequestId == requestId);
            if (session != null && session.IsActive && !session.IsExpired)
            {
                return session;
            }
            return null;
        }

        // Logout (invalidate token)
        public void InvalidateToken(string jwtToken)
        {
            try
            {
                _sessions.Delete(jwtToken);
            }
            catch { }
        }

        public Task InvalidateTokenAsync(string jwtToken)
        {
            InvalidateToken(jwtToken);
            return Task.CompletedTask;
        }

        // Logout (invalidate token)
        public void InvalidateUserTokens(string userName)
        {
            try
            {
                _sessions.DeleteMany(x => x.UserName.Equals(userName, StringComparison.OrdinalIgnoreCase));
            }
            catch { }
        }

        public Task InvalidateUserTokensAsync(string userName)
        {
            InvalidateUserTokens(userName);
            return Task.CompletedTask;
        }

        public void InvalidateResetPasswordToken(string requestId)
        {
            var session = _resetPasswordSessions.FindOne(x => x.RequestId == requestId);
            if (session != null)
            {
                session.IsActive = false;
                _resetPasswordSessions.Update(session);
            }


        }

        // Refresh token
        public UserSession? TryRefreshToken(string oldJwtToken, string oldRefreshToken)
        {
            var oldSession = _sessions.FindOne(x => x.JwtToken == oldJwtToken);
            if (!IsTokenValid(oldJwtToken))
            {
                return null;
            }

            if (oldSession.RefreshToken != oldRefreshToken)
            {
                return null;
            }

            // Invalidate old token
            oldSession.IsActive = false;
            _sessions.Update(oldSession);

            var newJwtToken = JwtTokenRepository.GenerateToken(oldJwtToken);
            // Create new session
            var newSession = new UserSession
            {
                JwtToken = newJwtToken,
                UserName = oldSession.UserName,
                RefreshToken = Guid.NewGuid().ToString(),
                IssuedAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddSeconds(oldSession.LifeTimeInSeconds),
                LifeTimeInSeconds = oldSession.LifeTimeInSeconds,
                IsActive = true
            };

            _sessions.Insert(newSession);
            return newSession;
        }

        public Task<UserSession?> TryRefreshTokenAsync(string oldJwtToken, string oldRefreshToken)
        {
            return Task.FromResult(TryRefreshToken(oldJwtToken, oldRefreshToken));

        }
        // Membersihkan session yang expired && non active
        public void CleanupExpiredSessions(object? state)
        {
           
            _sessions.DeleteMany(x => DateTime.UtcNow > x.ExpiresAt || !x.IsActive);
            _resetPasswordSessions.DeleteMany(x => DateTime.UtcNow > x.ExpiresAt || !x.IsActive);            
        }

        


      
        public void Dispose()
        {
            _cleanupTimer?.Dispose();
            _db?.Dispose();
            _logger.LogInformation("User Session Service disposed");
        }
    }
}
