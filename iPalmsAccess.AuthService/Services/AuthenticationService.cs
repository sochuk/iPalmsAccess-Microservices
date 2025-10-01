using iPalmsAccess.AuthService.Data;
using iPalmsAccess.AuthService.Models;
using iPalmsAccess.Entity.AM.Context;
using iPalmsAccess.Entity.AM.Models;
using iPalmsAccess.Entity.Audit.Context;
using iPalmsAccess.Entity.Context;
using iPalmsAccess.Shared.EFCoreUtilities;
using iPalmsAccess.Shared.Exceptions;
using iPalmsAccess.Shared.Models;
using iPalmsAccess.Shared.Services;
using iPalmsAccess.Shared.Utilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;

namespace iPalmsAccess.AuthService.Services
{
    public class AuthenticationService : IAuthenticationService
    {
        private const string PasswordEncryptionKey = "am321pwd";
        private readonly AMContext _amContext;
        private readonly AuditContext _auditContex;
        private string _serviceName = "Authentication";
        private readonly UserSessionService _userSessionService;
        private readonly AppSetting _appSetting;
        private readonly IConfiguration _configuration;
        private readonly IMemoryCache _cache;
        private readonly ILogger<AuthenticationService> _logger;
        private readonly IMessageQueueService _messageQueue;
        private readonly IEmailSender _emailSender;

        public AuthenticationService(
            AMContext amContext,
            AuditContext auditContext,
            UserSessionService userSessionService,
            IOptions<AppSetting> appSettings,
            IConfiguration configuration,
            IMemoryCache cache,
            ILogger<AuthenticationService> logger,
            IMessageQueueService messageQueue,
            IEmailSender emailSender)
        {
            _amContext = amContext;
            _auditContex = auditContext;
            _appSetting = appSettings.Value;
            _userSessionService = userSessionService;
            _configuration = configuration;
            _cache = cache;
            _logger = logger;
            _messageQueue = messageQueue;
            _emailSender = emailSender;
        }

        private async Task<AuthenticationConfig> GetRelatedConfigAsync(PMSContext pmsContext)
        {
            var configValues = await pmsContext.MCONFIG
                .Where(d =>
                    d.NAME == Constants.CfgPMSMMultiDeviceOneUser ||
                    d.NAME == Constants.CfgPMSMMultiUserOneDevice)
                .ToDictionaryAsync(d => d.NAME, d => d.VALUE, StringComparer.OrdinalIgnoreCase);

            return new AuthenticationConfig
            {
                ConfigAllowMultiDeviceOneUser = configValues.TryGetValue(Constants.CfgPMSMMultiDeviceOneUser, out var multiDeviceVal) &&
                                                string.Equals(multiDeviceVal, Constants.CfgPMSMMultiDeviceOneUserTrue, StringComparison.OrdinalIgnoreCase),

                ConfigAllowMultiUserOneDevice = configValues.TryGetValue(Constants.CfgPMSMMultiUserOneDevice, out var multiUserVal) &&
                                                string.Equals(multiUserVal, Constants.CfgPMSMMultiUserOneDeviceTrue, StringComparison.OrdinalIgnoreCase)
            };
        }

        public async Task<AuthenticationResponse> LoginAsync(string userName, string password, PMSContext pmsContext)
        {
            try
            {
                AuthenticationResults authenticationResult;

                var user = AuthenticateUserAsync(userName, password, string.Empty, false, out authenticationResult);
                switch (authenticationResult)
                {
                    case AuthenticationResults.AccountDoesNotExist:
                        throw new Exception("User name atau password anda salah.");
                    case AuthenticationResults.WrongPassword:
                        throw new Exception("User name atau password anda salah.");
                    case AuthenticationResults.InActiveAcount:
                        throw new Exception("User anda tidak aktif." + Environment.NewLine + "Anda tidak dapat login sekarang.");
                    case AuthenticationResults.LockedAccount:
                        throw new Exception("User anda terkunci." + Environment.NewLine + "Anda tidak dapat login sekarang.");
                    case AuthenticationResults.SystemError:
                        throw new Exception("System error" + Environment.NewLine + "Mohon hubungi IT Helpdesk");
                }


                _auditContex.SaveAuditTrail(userName, "Login", "Success");
                var now = DateTime.Now;
                var reloginTime = now.AddDays(_appSetting.MobileAuthExpirationDays);

                var result = new AuthenticationResponse
                {
                    UserID = user.ALIAS,
                    UserFullName = user.NAME,
                    IsLocked = user.LOCKED,
                    UserEmail = user.EMAIL,
                    UserLocID = user.LOCID,
                    InvalidLogin = user.INVALID,
                    UserNIK = user.NIK,
                    LastUpdateDate = user.UPDATED,
                    ValidFrom = user.VALIDFROM,
                    ValidTo = user.VALIDTO,
                    ServerTime = StandardUtility.GetUnixTimeFromDateTime(now.ToUniversalTime()),
                    MustReloginTime = StandardUtility.GetUnixTimeFromDateTime(reloginTime.ToUniversalTime()),
                    MobileAuthExpirationDays = _appSetting.MobileAuthExpirationDays
                };

                var webSession = _userSessionService.NewLoginSession(userName, user.PASSWORD, user.NAME, string.Empty);

                if (!String.IsNullOrWhiteSpace(user.NIK) && pmsContext != null)
                {
                    var employee = pmsContext.MEMPLOYEE.FirstOrDefault(d => d.EMPID.Equals(user.NIK));
                    if (employee != null)
                    {
                        result.UserFullName = employee.EMPNAME;
                        result.UserNIK = employee.EMPID;
                    }
                }
                result.Token = webSession.JwtToken;
                result.RefreshToken = webSession.RefreshToken;
                // Log successful login
                await _messageQueue.EnqueueAsync("UserLogin", new { Username = userName, Token = webSession.JwtToken, Timestamp = DateTime.UtcNow });

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Login failed for user: {Username}", userName);
                throw;
            }
        }

        public async Task<AuthenticationResponse> MobileLoginAsync(string userName, string password, string deviceId, PMSContext pmsContext)
        {
            try
            {
                string errorMessage = string.Empty;
                if (string.IsNullOrWhiteSpace(userName))
                    throw new Exception("User name atau password anda salah.");

                AuthenticationResults authenticationResult;

                var user = AuthenticateUserAsync(userName, password, string.Empty, false, out authenticationResult);
                switch (authenticationResult)
                {
                    case AuthenticationResults.AccountDoesNotExist:
                        throw new Exception("User name atau password anda salah.");
                    case AuthenticationResults.WrongPassword:
                        throw new Exception("User name atau password anda salah.");
                    case AuthenticationResults.InActiveAcount:
                        throw new Exception("User anda tidak aktif." + Environment.NewLine + "Anda tidak dapat login sekarang.");
                    case AuthenticationResults.LockedAccount:
                        throw new Exception("User anda terkunci." + Environment.NewLine + "Anda tidak dapat login sekarang.");
                    case AuthenticationResults.ExpiredPassword:
                        throw new Exception("Password kadaluarsa" + Environment.NewLine + ", Silakan ubah password melalui PMS Web");
                    case AuthenticationResults.SystemError:
                        throw new Exception("System error" + Environment.NewLine + "Mohon hubungi IT Helpdesk");
                }

                var uniqueId = await AuthenticateDeviceAsync(userName, deviceId, pmsContext);
                var now = DateTime.Now;
                var reloginTime = now.AddDays(_appSetting.MobileAuthExpirationDays);

                var result = new AuthenticationResponse
                {
                    UserID = user.ALIAS,
                    UserFullName = user.NAME,
                    IsLocked = user.LOCKED,
                    UserEmail = user.EMAIL,
                    UserLocID = user.LOCID,
                    InvalidLogin = user.INVALID,
                    UserNIK = user.NIK,
                    LastUpdateDate = user.UPDATED,
                    ValidFrom = user.VALIDFROM,
                    ValidTo = user.VALIDTO,
                    ServerTime = StandardUtility.GetUnixTimeFromDateTime(now.ToUniversalTime()),
                    AuthId = uniqueId.ToString("000000"),
                    MobileAuthExpirationDays = _appSetting.MobileAuthExpirationDays,
                    MustReloginTime = StandardUtility.GetUnixTimeFromDateTime(reloginTime.ToUniversalTime())
                };

                _auditContex.SaveAuditTrail(userName, "Login", "Success");
                var webSession = _userSessionService.NewLoginSession(userName, user.PASSWORD, user.NAME, deviceId);
                result.Token = webSession.JwtToken;
                result.RefreshToken = webSession.RefreshToken;
                if (!String.IsNullOrWhiteSpace(user.NIK) && pmsContext != null)
                {
                    var employee = pmsContext.MEMPLOYEE.FirstOrDefault(d => d.EMPID.Equals(user.NIK));
                    if (employee != null)
                    {
                        result.UserFullName = employee.EMPNAME;
                        result.UserNIK = employee.EMPID;
                    }
                }

                await _messageQueue.EnqueueAsync("Mobile Login", new { Username = userName, Token = webSession.JwtToken, Timestamp = DateTime.UtcNow });
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Mobile login failed for user: {Username}, device: {DeviceId}", userName, deviceId);
                throw;
            }
        }

        public async Task<UserSession?> ExtendSessionAsync(string token, string refreshToken)
        {
            try
            {
                return await Task.FromResult(_userSessionService.TryRefreshToken(token, refreshToken));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "LoginBySession failed");
                throw;
            }
        }

        public async Task<UserSession> ChangePasswordAsync(string token, string oldPassword, string newPassword)
        {
            try
            {
                
                return await Task.FromResult(ChangePassword(token, oldPassword, newPassword));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Change Password failed");
                throw;
            }
        }

        public async Task<bool> LogoutAsync(string token)
        {
            try
            {
                return Logout(token);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Logout failed");
                throw;
            }
        }

        public async Task<bool> ResetPasswordRequestAsync(string userNameOrEmail)
        {
            try
            {
               
                VAMUSER user = _amContext.VAMUSER.FirstOrDefault(d => d.EMAIL.Equals(userNameOrEmail) || d.ALIAS.Equals(userNameOrEmail));
                if (user == null)
                    throw new Exception("User tidak ditemukan");
                if (string.IsNullOrWhiteSpace(user.EMAIL))
                    throw new Exception("User tidak memiliki email, silakan hubungi IT Helpdesk");

                if (string.IsNullOrWhiteSpace(_appSetting.UIResetPasswordTokenProcessor) || string.IsNullOrWhiteSpace(_appSetting.UIResetPasswordPage))
                    throw new Exception("Reset password belum dikonfigurasi, silakan hubungi IT Helpdesk");

                var session = _userSessionService.NewResetPasswordSession(user.ALIAS);
                var url = _appSetting.UIResetPasswordTokenProcessor.Replace("{token}", session?.RequestId);
                var message = _appSetting.UIResetPasswordMessage.Replace("{name}", user.NAME).Replace("{link}", url);
                if (string.IsNullOrWhiteSpace(message))
                    message = url;
                MailMessage mailMessage = new MailMessage();
                mailMessage.Subject = "[PMS] Permintaan reset password " + user.ALIAS;
                mailMessage.To.Add(new MailAddress(user.EMAIL, user.NAME));
                mailMessage.IsBodyHtml = true;
                mailMessage.Body = message;
                await _messageQueue.EnqueueAsync("ResetPasswordRequestAsync", _emailSender.SendEmailAsync(mailMessage));

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "ResetPasswordRequestAsync failed for user: {Username}", userNameOrEmail);
                throw;
            }
        }

        public async Task<bool> ResetPasswordAsync(string token, string newPassword)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(newPassword))
                    throw new Exception("Password baru tidak boleh kosong");
                if (newPassword.Length <= 2)
                    throw new Exception("Password baru harus lebih dari 2 karakter");
                var session = _userSessionService.ValidateResetPasswordToken(token);
                if (session == null)
                    throw new Exception("Token untuk reset password tidak valid");
               
                AuthenticationResults result;
                VAMUSER amUser = ChangePasswordByToken(session.UserName, newPassword,  out result);
                throwInvalidAuthorization(session.UserName, string.Empty, result);
                _userSessionService.InvalidateResetPasswordToken(token);

                await _messageQueue.EnqueueAsync("ResetPasswordAsync", new { Username = session.UserName, Result = result, Timestamp = DateTime.UtcNow });
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "ResetPasswordAsync failed");
                throw;
            }
        }

        public async Task<VAMUSER> GetUserInfoAsync(string userNameorEmail)
        {
            var result = new VAMUSER();
            try
            {
                
                var user = _amContext.VAMUSER.FirstOrDefault(d => d.ALIAS.Equals(userNameorEmail) || d.EMAIL.Equals(userNameorEmail));
                result = user;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetUserInfoAsync failed for user : {Username}", userNameorEmail);
                result = new VAMUSER();
            }
            return result;
        }

        public async Task<bool> ClearUserDeviceAsync(string userName, string deviceId)
        {
            try
            {
                var predicate = PredicateBuilder.True<AMUSERDEVICE>();
                if (!string.IsNullOrWhiteSpace(userName))
                    predicate = predicate.And(d => d.USERID.Equals(userName));
                if (!string.IsNullOrWhiteSpace(deviceId))
                    predicate = predicate.And(d => d.DEVICEID.Equals(deviceId));
                
                var devices = _amContext.AMUSERDEVICE.Where(predicate).ToList();
                if (!StandardUtility.IsEmptyList(devices))
                {
                    _amContext.AMUSERDEVICE.RemoveRange(devices);
                    _amContext.SaveChanges();
                }

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "ClearUserDeviceAsync failed for user : {Username}", userName);
                throw;
            }
        }

        private VAMUSER AuthenticateUserAsync(string userName, string password, string newPassword, bool isPasswordEncrypted,out AuthenticationResults result)
        {
           

            if (string.IsNullOrEmpty(userName))
            {
                result = AuthenticationResults.AccountDoesNotExist;
                return null;
            }

            var user = _amContext.VAMUSER.FirstOrDefault(d => d.ALIAS.Equals(userName));
            if (user == null)
            {
                result = AuthenticationResults.AccountDoesNotExist;
                _logger.LogError($"[{_serviceName}]Username '{userName}' tidak ditemukan");
                return null;
            }

            string encPassword = isPasswordEncrypted ? password : PMSEncryption.Encrypt(password, PasswordEncryptionKey);

            return AuthenticateUser(user, encPassword, newPassword, _amContext, out result);
        }

        private VAMUSER AuthenticateUser(VAMUSER user, string encryptedPassword, string newPassword, AMContext context, out AuthenticationResults result)
        {

            var currDate = context.GetServerTime();
            result = AuthenticationResults.Ok;

            if (user == null)
            {
                result = AuthenticationResults.AccountDoesNotExist;

                return null;
            }

            if (!(user.VALIDFROM <= currDate && user.VALIDTO >= currDate))
            {
                result = AuthenticationResults.InActiveAcount;
                _logger.LogError($"[{_serviceName}]Username '{user.ALIAS}' tidak aktif");
                return user;
            }

            if (user.LOCKED)
            {
                result = AuthenticationResults.LockedAccount;
                _logger.LogError($"[{_serviceName}]Username '{user.ALIAS}' terkunci");
                return user;
            }

            try
            {

                if (encryptedPassword != user.PASSWORD)
                {
                    var amUser = context.AMUSER.AsNoTracking().FirstOrDefault(d => d.ID == user.ID);
                    amUser.INVALID += 1;
                    if (amUser.INVALID >= 20)
                        amUser.LOCKED = true;
                    context.Update(amUser);
                    context.SaveChanges();

                    result = AuthenticationResults.WrongPassword;
                    user.LOCKED = amUser.LOCKED;
                    user.INVALID = amUser.INVALID;

                    _logger.LogError($"[{_serviceName}]Username '{user.ALIAS}' password salah sebanyak {user.INVALID} kali");
                    return user;
                }

                bool changePassword = !string.IsNullOrWhiteSpace(newPassword);

                if (user.INVALID > 0 || changePassword)
                {
                    var amUser = context.AMUSER.AsNoTracking().FirstOrDefault(d => d.ID == user.ID);
                    amUser.INVALID = 0;
                    amUser.LOCKED = false;
                    if (changePassword)
                    {
                        amUser.PASSWORD = PMSEncryption.Encrypt(newPassword, PasswordEncryptionKey);
                        amUser.PASSEXPIRED = currDate.AddDays(90);
                        _logger.LogError($"[{_serviceName}]Username '{user.ALIAS}' sukses ubah password");
                    }
                    context.Update(amUser);
                    context.SaveChanges();
                }
                if (user.PASSEXPIRED <= currDate)
                {
                    result = AuthenticationResults.ExpiredPassword;
                    _logger.LogError($"[{_serviceName}]Username '{user.ALIAS}' password kadaluarsa");
                }
                return user;

            }
            catch (Exception ex)
            {
                throw;
            }
        }

        private VAMUSER? AuthenticateUser(string userName, string password, string newPassword, bool isPasswordEncrypted, out AuthenticationResults result)
        {
            

            if (string.IsNullOrEmpty(userName))
            {
                result = AuthenticationResults.AccountDoesNotExist;
                return null;
            }

            var user = _amContext.VAMUSER.FirstOrDefault(d => d.ALIAS.Equals(userName));
            if (user == null)
            {
                result = AuthenticationResults.AccountDoesNotExist;
                _logger.LogError($"[{_serviceName}]Username '{userName}' tidak ditemukan");
                return null;
            }
            string encPassword = isPasswordEncrypted ? password : PMSEncryption.Encrypt(password, PasswordEncryptionKey);

            return AuthenticateUser(user, encPassword, newPassword, _amContext, out result);
        }

        private async Task<int> AuthenticateDeviceAsync(string userName, string deviceId, PMSContext pmsContext)
        {

            if (string.IsNullOrWhiteSpace(deviceId))
                throw new Exception("Device tidak dikenal");
            if (string.IsNullOrWhiteSpace(userName))
                throw new Exception("Username tidak boleh kosong");

            DateTime now = DateTime.Now;
            var config = await GetRelatedConfigAsync(pmsContext);

            var activatedDevices = await _amContext.AMUSERDEVICE.Where(d => (d.DEVICEID.Equals(deviceId) || d.USERID.Equals(userName)) && d.STATUS == Constants.TransactionStatusApproved).ToListAsync();
            if (StandardUtility.IsEmptyList(activatedDevices))
            {
                var newUserDevice = new AMUSERDEVICE { USERID = userName, DEVICEID = deviceId, CREATED = now, STATUS = "A", UPDATED = now };
                _amContext.AMUSERDEVICE.Add(newUserDevice);
                await _amContext.SaveChangesAsync();
                return newUserDevice.ID;
            }

            if (!config.ConfigAllowMultiUserOneDevice)
            {
                if (activatedDevices.Where(d => !d.USERID.Equals(userName) && d.DEVICEID.Equals(deviceId)).Count() > 0)
                    throw new Exception("Device ini terdaftar atas nama user lain, silakan hubungi IT");
            }

            if (!config.ConfigAllowMultiDeviceOneUser)
            {
                if (activatedDevices.Where(d => d.USERID.Equals(userName) && !d.DEVICEID.Equals(deviceId)).Count() > 0)
                    throw new Exception($"User {userName} terdaftar menggunakan device lain, silakan hubungi IT");
            }
            var thisDevice = activatedDevices.FirstOrDefault(d => d.USERID.Equals(userName) && d.DEVICEID.Equals(deviceId) && d.STATUS == Constants.TransactionStatusApproved);
            if (thisDevice != null)
            {

                thisDevice.UPDATED = now;
                _amContext.Update(thisDevice);
                await _amContext.SaveChangesAsync();
                return thisDevice.ID;
            }
            else
            {
                var newUserDevice = new AMUSERDEVICE { USERID = userName, DEVICEID = deviceId, CREATED = now, STATUS = "A", UPDATED = now };
                _amContext.AMUSERDEVICE.Add(newUserDevice);
                _amContext.SaveChangesAsync();
                return newUserDevice.ID;
            }
        }

        private string GetSessionHeader(IHeaderDictionary headers)
        {
            string result = string.Empty;

            try
            {
                result = headers["X-Session"];
            }
            catch { result = string.Empty; }
            return result;
        }

        private string GetLoginBearer(IHeaderDictionary headers)
        {
            string result = string.Empty;

            try
            {
                result = headers["Authorization"].ToArray()[0];
                if (result.ToLower().StartsWith("bearer "))
                    result = result.Substring(7);
                else
                    result = string.Empty;
            }
            catch { result = string.Empty; }
            return result;
        }

        

        private UserSession ChangePassword(string token, string oldPassword, string newPassword)
        {
            if (string.IsNullOrWhiteSpace(newPassword))
                throw new Exception("Password baru tidak boleh kosong");
            if (newPassword == oldPassword)
                throw new Exception("Password baru tidak boleh sama dengan password sebelumnya");
            if (newPassword.Length <= 2)
                throw new Exception("Password baru harus lebih dari 3 karakter");

            var userSession = _userSessionService.GetUserSession(token);
            if (userSession == null)
            {
                throw new Exception("Invalid token");
            }

            var decodedToken = JwtTokenRepository.DecodeToken(token);
            AuthenticationResults result;
            VAMUSER amUser = AuthenticateUser(userSession.UserName, oldPassword, newPassword, false, out result);
            throwInvalidAuthorization(userSession.UserName, oldPassword, result);
            _userSessionService.InvalidateUserTokens(userSession.UserName);

            return _userSessionService.NewLoginSession(userSession.UserName, amUser.PASSWORD, decodedToken.FullName, decodedToken.DeviceID);
        }

        private bool Logout(string tokenString)
        {
            try
            {
                _userSessionService.InvalidateToken(tokenString);
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        private VAMUSER ChangePasswordByToken(string id, string newPassword, out AuthenticationResults result)
        {

            var currDate = DateTime.Now;
            result = AuthenticationResults.Ok;

            if (string.IsNullOrEmpty(id))
            {
                result = AuthenticationResults.AccountDoesNotExist;
                return null;
            }

            var user = _amContext.VAMUSER.FirstOrDefault(d => d.ALIAS.Equals(id));
            if (user == null)
            {
                result = AuthenticationResults.AccountDoesNotExist;
                return null;
            }

            if (!(user.VALIDFROM <= currDate && user.VALIDTO >= currDate))
            {
                result = AuthenticationResults.InActiveAcount;
                return user;
            }

            string encryptedNewPassword = PMSEncryption.Encrypt(newPassword, PasswordEncryptionKey);

            if (user.PASSWORD == encryptedNewPassword)
                throw new Exception("Password baru tidak boleh sama dengan password sebelumnya");


            var amUser = _amContext.AMUSER.FirstOrDefault(d => d.ID.Equals(user.ID));

            amUser.INVALID = 0;
            amUser.LOCKED = false;
            amUser.PASSWORD = encryptedNewPassword;
            amUser.PASSEXPIRED = currDate.AddDays(90);
            _amContext.Update(amUser);
            _amContext.SaveChanges();

            return _amContext.VAMUSER.FirstOrDefault(d => d.ALIAS.Equals(id));
        }

        private void throwInvalidAuthorization(string userName, string password, AuthenticationResults authenticationResults)
        {
            switch (authenticationResults)
            {
                case AuthenticationResults.AccountDoesNotExist:
                    throw new Exception("User name atau password anda salah.");
                case AuthenticationResults.WrongPassword:
                    throw new Exception("User name atau password anda salah.");
                case AuthenticationResults.InActiveAcount:
                    throw new Exception("User anda tidak aktif." + Environment.NewLine + "Anda tidak dapat login sekarang.");
                case AuthenticationResults.LockedAccount:
                    throw new Exception("User anda terkunci." + Environment.NewLine + "Anda tidak dapat login sekarang.");
                case AuthenticationResults.SystemError:
                    throw new Exception("System error" + Environment.NewLine + "Mohon hubungi IT Helpdesk");
            }
        }

        public static byte[] Encrypt(byte[] clearData, byte[] Key, byte[] IV)
        {
            var ms = new MemoryStream();
            var alg = Aes.Create();
            alg.Key = Key;
            alg.IV = IV;

            var cs = new CryptoStream(ms, alg.CreateEncryptor(), CryptoStreamMode.Write);
            cs.Write(clearData, 0, clearData.Length);
            cs.Close();

            var encryptedData = ms.ToArray();

            return encryptedData;
        }

        private string EncryptPassword(string password)
        {
            var clearBytes = Encoding.Unicode.GetBytes(password);
            var passwordEncryptionKey = _configuration["Encryption:PasswordKey"] ?? "am321pwd";

            var pdb = new PasswordDeriveBytes(passwordEncryptionKey,
                                              new byte[] {0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d,
                                                          0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76});

            var encryptedData = Encrypt(clearBytes,
                                        pdb.GetBytes(32), pdb.GetBytes(16));

            return Convert.ToBase64String(encryptedData);
        }
    }
    public class AuthenticationConfig
    {
        public bool ConfigAllowMultiUserOneDevice { get; set; }
        public bool ConfigAllowMultiDeviceOneUser { get; set; }

    }
    public enum AuthenticationResults
    {
        SystemError = -1,
        AccountDoesNotExist = 0,
        ExpiredPassword = 4,
        InActiveAcount = 5,
        LockedAccount = 2,
        Ok = 1,
        WrongPassword = 3
    }
}