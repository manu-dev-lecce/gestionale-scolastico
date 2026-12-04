using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using ProgettoAPI.BL.Services.IServices;
using ProgettoAPI.Models.Configurations;
using ProgettoAPI.Models.Dto;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace ProgettoAPI.BL.Services
{
    public class LoginService : ILoginService
    {
        private readonly JwtConfiguration _jwtConfiguration;
        private readonly List<DemoAuthUser> _demoUsers;

        public LoginService(
            IOptions<JwtConfiguration> jwtConfiguration,
            IOptions<List<DemoAuthUser>> demoUsers)
        {
            _jwtConfiguration = jwtConfiguration.Value;
            _demoUsers = demoUsers.Value;
        }

        public LoginResponseDto? Login(CredenzialeDto credenziali)
        {
            if (string.IsNullOrWhiteSpace(credenziali.Username) ||
                string.IsNullOrWhiteSpace(credenziali.Password))
            {
                return null;
            }

            var matchedUser = _demoUsers.FirstOrDefault(u =>
                string.Equals(u.Username, credenziali.Username.Trim(), StringComparison.OrdinalIgnoreCase) &&
                !string.IsNullOrWhiteSpace(u.Password) &&
                !string.Equals(u.Password, "CHANGE_ME_DEV_ONLY", StringComparison.Ordinal) &&
                string.Equals(u.Password, credenziali.Password, StringComparison.Ordinal));

            if (matchedUser is null)
            {
                return null;
            }

            byte[] keyBytes;
            try
            {
                keyBytes = Convert.FromBase64String(_jwtConfiguration.Key);
            }
            catch (FormatException ex)
            {
                throw new InvalidOperationException(
                    "JwtConfiguration:Key non è configurata come chiave Base64 valida. Impostala tramite dotnet user-secrets.",
                    ex);
            }

            if (keyBytes.Length < 32)
            {
                throw new InvalidOperationException(
                    "JwtConfiguration:Key deve contenere almeno 32 byte (256 bit) in Base64. Impostala tramite dotnet user-secrets.");
            }

            var securityKey = new SymmetricSecurityKey(keyBytes);
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var now = DateTime.UtcNow;
            var expireDate = _jwtConfiguration.ExpireMinutes > 0
                ? now.AddMinutes(_jwtConfiguration.ExpireMinutes)
                : now.AddDays(_jwtConfiguration.ExpireDays > 0 ? _jwtConfiguration.ExpireDays : 1);

            var claims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.Sub, matchedUser.Username),
                new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new(ClaimTypes.Name, matchedUser.Username)
            };

            foreach (var role in matchedUser.Roles.Where(r => !string.IsNullOrWhiteSpace(r)))
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            var tokenObj = new JwtSecurityToken(
                issuer: _jwtConfiguration.Issuer,
                audience: _jwtConfiguration.Audience,
                claims: claims,
                notBefore: now,
                expires: expireDate,
                signingCredentials: credentials);

            var token = new JwtSecurityTokenHandler().WriteToken(tokenObj);

            return new LoginResponseDto
            {
                Token = token,
                ExpiresAtUtc = expireDate,
                Username = matchedUser.Username,
                Roles = matchedUser.Roles.ToList()
            };
        }
    }
}
