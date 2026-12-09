using DotNetBase.Domain.Enums;
using DotNetBase.Persistence.Helpers;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace DotNetBase.Persistence.Services
{
    public class JwtTokenService(JwtAuthOptions jwtAuthOptions)
    {
        private static readonly TimeSpan AccessTokenLifetime = TimeSpan.FromMinutes(15);
        private static readonly TimeSpan RefreshTokenLifetime = TimeSpan.FromDays(2);

        public string GenerateAccessToken(AuthRole[] roles, int userId, string displayName)
        {
            var claims = new List<Claim>
            {
                new("displayName", displayName),
                new("userId", userId.ToString()),
                new("token_type", "access"),
            };
            claims.AddRange(roles.Select(r => new Claim("role", r.ToString())));

            return WriteToken(claims, AccessTokenLifetime);
        }

        public string GenerateRefreshToken(int userId)
        {
            var claims = new List<Claim>
            {
                new("userId", userId.ToString()),
                new("token_type", "refresh"),
            };

            return WriteToken(claims, RefreshTokenLifetime);
        }

        private string WriteToken(IEnumerable<Claim> claims, TimeSpan lifetime)
        {
            var now = DateTime.UtcNow;
            var jwt = new JwtSecurityToken(
                issuer: jwtAuthOptions.Issuer,
                claims: claims,
                notBefore: now,
                expires: now.Add(lifetime),
                signingCredentials: new SigningCredentials(jwtAuthOptions.GetSymmetricSecurityKey(), SecurityAlgorithms.HmacSha256)
            );
            return new JwtSecurityTokenHandler().WriteToken(jwt);
        }
    }
}
