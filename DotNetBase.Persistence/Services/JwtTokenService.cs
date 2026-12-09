using DotNetBase.Domain.Entities.Auth;
using DotNetBase.Persistence.Helpers;
using DotNetBase.Persistence.Interfaces;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace DotNetBase.Persistence.Services
{
    public class JwtTokenService(JwtAuthOptions jwtAuthOptions) : IJwtTokenService
    {
        public AccessToken CreateAccessToken(User user, Guid sessionId)
        {
            var claims = new List<Claim>
            {
                new(AuthClaims.UserId, user.Id.ToString()),
                new(AuthClaims.Email, user.Email),
                new(AuthClaims.Name, user.DisplayName),
                new(AuthClaims.Role, user.Role.ToString()),
                new(AuthClaims.SessionId, sessionId.ToString()),
                new(AuthClaims.TokenId, Guid.NewGuid().ToString("N")),
            };

            var now = DateTime.UtcNow;
            var expiresAt = now.Add(jwtAuthOptions.AccessTokenLifetime);

            var jwt = new JwtSecurityToken(
                issuer: jwtAuthOptions.Issuer,
                claims: claims,
                notBefore: now,
                expires: expiresAt,
                signingCredentials: new SigningCredentials(jwtAuthOptions.GetSymmetricSecurityKey(), SecurityAlgorithms.HmacSha256)
            );

            return new AccessToken(new JwtSecurityTokenHandler().WriteToken(jwt), expiresAt);
        }
    }
}
