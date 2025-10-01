//using Microsoft.Extensions.Options;
//using Microsoft.EntityFrameworkCore;
//using iPalmsAccess.Entity.AM.Models;
//using iPalmsAccess.Entity.AM.Context;
//using iPalmsAccess.Shared.EFCoreUtilities;
//using iPalmsAccess.Shared.Exceptions;
//using iPalmsAccess.Shared.Services;
//using Microsoft.Extensions.Logging;

//namespace iPalmsAccess.AuthService.Services
//{
//    public class XWebSessionService
//    {
//        private List<WebSession> _activeSessions;
//        private readonly IBackgroundTaskQueue _taskQueue;
//        private readonly ILogger<WebSessionService> _logger;
//        private AMContext _context;

//        public WebSessionService(IOptions<Shared.Models.ConnectionString> connectionStrings, ILogger<WebSessionService> logger, IBackgroundTaskQueue taskQueue)
//        {
//            _taskQueue = taskQueue;
//            _logger = logger;
//            _context = new AMContext(DBContextOption<AMContext>.GetOptions(connectionStrings.Value.AM, Constants.ConnectionStringEncryptKey));
//            LoadSessions();

//        }

//        private void LoadSessions()
//        {
//            try
//            {
//                _activeSessions = _context.WebSession.AsNoTracking().Where(d => d.ExpiredDate > DateTime.Now).ToList();
//            }
//            catch { }
//            if (_activeSessions == null)
//                _activeSessions = new List<WebSession>();
//        }

//        public void RemoveExpiredSessions()
//        {
//            RemoveSession(string.Empty);
//        }

//        public void RemoveSession(string tokenString)
//        {
//            _activeSessions.RemoveAll(d => d.Token.Equals(tokenString) || d.ExpiredDate < DateTime.Now);

//            _taskQueue.QueueBackgroundWorkItem(async token =>
//            {
//                try
//                {
//                    _logger.LogInformation("[Start]Removing expired sessions from database");
//                    var expiredSessions = _context.WebSession.AsNoTracking().Where(d => d.Token.Equals(tokenString) || d.ExpiredDate < DateTime.Now).ToList();
//                    _context.WebSession.RemoveRange(expiredSessions);
//                    await _context.SaveChangesAsync();
//                    _logger.LogInformation("[Finish]Removing expired sessions from database");
//                }
//                catch (Exception ex)
//                {
//                    _logger.LogError("[Error]Removing expired sessions from database : " + ExceptionMessage.GetAllExceptionMessage(ex));
//                }
//            });
//        }

//        public WebSession ValidateSession(string tokenString)
//        {
//            //RemoveExpiredSessions(context);
//            RemoveExpiredSessions();
//            var activeSession = _activeSessions.FirstOrDefault(d => d.Token == tokenString);
//            if (activeSession != null)
//            {
//                var decodedToken = JwtTokenRepository.DecodeToken(tokenString);
//                if (decodedToken.Key == activeSession.Password)
//                {
//                    if (!decodedToken.ForResetPassword)
//                    {
//                        activeSession.LastAccess = DateTime.Now;

//                        _taskQueue.QueueBackgroundWorkItem(async token =>
//                        {
//                            try
//                            {
//                                _logger.LogInformation("[Start]Update active sessions to database");
//                                _context.Update(activeSession);
//                                await _context.SaveChangesAsync();
//                                _logger.LogInformation("[Finish]Update active sessions to database");
//                            }
//                            catch (Exception ex)
//                            {
//                                _logger.LogError("[Error]Update active sessions to database : " + ExceptionMessage.GetAllExceptionMessage(ex));
//                            }

//                        });
//                    }
//                    activeSession.DecodedToken = decodedToken;
//                }
//                else
//                    throw new ExceptionInvalidToken();

//            }
//            return activeSession;
//        }

//        public WebSession NewSession(string userName, string password, string fullName, bool changePassword, bool resetPassword, string deviceID)
//        {
//            string tokenString = JwtTokenRepository.GenerateToken(userName, password, fullName, changePassword, resetPassword, string.Empty, deviceID);
//            return RegisterSession(tokenString, resetPassword, password);
//        }

//        public WebSession NewSession(string userName, string password, string fullName, bool changePassword, bool resetPassword, string url, string deviceID)
//        {
//            string tokenString = JwtTokenRepository.GenerateToken(userName, password, fullName, changePassword, resetPassword, url, deviceID);
//            return RegisterSession(tokenString, resetPassword, password);
//        }

//        public WebSession NewSession(string tokenString)
//        {

//            var session = ValidateSession(tokenString);
//            WebSession newSession = null;
//            if (session != null)
//                newSession = NewSession(session.DecodedToken.UserName, session.DecodedToken.Key, session.DecodedToken.FullName, session.DecodedToken.ChangePassword, session.DecodedToken.ForResetPassword, session.DecodedToken.DeviceID);
//            return newSession;

//        }

//        public WebSession RegisterSession(DecodedToken token)
//        {

//            WebSession webSession = RegisterSession(token.TokenString, token.ForResetPassword, token.Key);
//            webSession.DecodedToken = token;
//            return webSession;
//        }

//        public WebSession RegisterSession(string tokenString, bool forResetPassword, string key)
//        {
//            RemoveExpiredSessions();
//            double lifeTime = forResetPassword ?
//                                JwtTokenRepository.LIFETIMERESETPASSWORDDAYS * 24 * 60 * 60 : JwtTokenRepository.LIFETIMESESSIONMINUTES * 60;
//            WebSession webSession = new WebSession
//            {
//                Token = tokenString,
//                ForResetPassword = forResetPassword,
//                LifeTimeInSeconds = (int)lifeTime,
//                LastAccess = DateTime.Now,
//                Password = key
//            };
//            _activeSessions.Add(webSession);
//            _taskQueue.QueueBackgroundWorkItem(async token =>
//            {
//                try
//                {
//                    _logger.LogInformation("[Start]Register new session to database");
//                    _context.WebSession.Add(webSession);
//                    await _context.SaveChangesAsync();
//                    _logger.LogInformation("[Finish]Register new session to database");
//                }
//                catch (Exception ex)
//                {
//                    _logger.LogError("[Error]Register new session to database : " + ExceptionMessage.GetAllExceptionMessage(ex));
//                }
//            });
//            return webSession;
//        }
//    }
//}
