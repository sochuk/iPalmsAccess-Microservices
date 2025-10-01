using iPalmsAccess.Entity.AM.Models;
using iPalmsAccess.Shared.Exceptions;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace iPalmsAccess.AuthService.Services
{
    public class JwtTokenService
    {
        private string _audience = string.Empty;
        private string _issuer = string.Empty;
        private string _publicKey = string.Empty;
        private string _privateKey = string.Empty;  
        private RsaSecurityKey _signingKey;
        public string PublicKey => _publicKey;
        public RsaSecurityKey SigningKey => _signingKey;

        public JwtTokenService(string audience, string issuer)
        {
            _audience = audience;
            _issuer = issuer;

            //Generate RSA Keys
            var rsa = RSA.Create(2048);
            _publicKey = rsa.ExportRSAPublicKeyPem();
            _privateKey = rsa.ExportRSAPrivateKeyPem();
            _signingKey = new RsaSecurityKey(rsa);
            
        }

        public string GenerateToken(string userName, string password, string fullName, bool changePassword, bool resetPassword, string url, string deviceID)
        {
            var credentials = new SigningCredentials(_signingKey, SecurityAlgorithms.RsaSha256);
           

            List<Claim> claims = new List<Claim>();
            claims.Add(new Claim("user", userName));
            claims.Add(new Claim("fullname", fullName));
            if (changePassword)
                claims.Add(new Claim("chgpwd", "1"));
            if (resetPassword)
                claims.Add(new Claim("rstpwd", "1"));
            if (!string.IsNullOrWhiteSpace(url))
                claims.Add(new Claim("url", url));
            if (!string.IsNullOrWhiteSpace(deviceID))
                claims.Add(new Claim("deviceid", deviceID));
            DateTime utcNow = DateTime.UtcNow;

            var tokenHandler = new JwtSecurityTokenHandler();
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                SigningCredentials = credentials,
                Expires = utcNow.AddDays(30),
                Issuer = _issuer,
                Audience = _audience
            };
            var token = tokenHandler.CreateToken(tokenDescriptor);
            var tokenString = tokenHandler.WriteToken(token);

            return tokenString;
        }

        public string GenerateToken(string oldJwtToken)
        {
            var credentials = new SigningCredentials(_signingKey, SecurityAlgorithms.RsaSha256);
            

            DecodedToken oldToken = DecodeToken(oldJwtToken);

            List<Claim> claims = new List<Claim>();
            claims.Add(new Claim("user", oldToken.UserName));
            claims.Add(new Claim("fullname", oldToken.FullName));
            if (oldToken.ChangePassword)
                claims.Add(new Claim("chgpwd", "1"));
            if (oldToken.ForResetPassword)
                claims.Add(new Claim("rstpwd", "1"));

            if (!string.IsNullOrWhiteSpace(oldToken.DeviceID))
                claims.Add(new Claim("deviceid", oldToken.DeviceID));




            var tokenHandler = new JwtSecurityTokenHandler();
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                SigningCredentials = credentials,
                Expires = DateTime.UtcNow.AddDays(30),
                Issuer = _issuer,
                Audience = _audience
            };
            var token = tokenHandler.CreateToken(tokenDescriptor);
            var tokenString = tokenHandler.WriteToken(token);

            return tokenString;
        }

        public static DecodedToken DecodeToken(string tokenString)
        {
            if (string.IsNullOrWhiteSpace(tokenString))
                return null;
            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.ReadJwtToken(tokenString);
            
            
            var result = new DecodedToken { TokenString = tokenString };

            foreach (var claim in token.Claims)
            {
                switch (claim.Type)
                {
                    case "user":
                        result.UserName = claim.Value;
                        break;
                    case "rstpwd":
                        result.ForResetPassword = claim.Value == "1";
                        break;
                    case "chgpwd":
                        result.ChangePassword = claim.Value == "1";
                        break;
                    case "fullname":
                        result.FullName = claim.Value;
                        break;
                    case "deviceid":
                        result.DeviceID = claim.Value;
                        break;
                    case "key":
                        result.Session = claim.Value;
                        break;
                }
            }



            return result;
        }

    }
}
