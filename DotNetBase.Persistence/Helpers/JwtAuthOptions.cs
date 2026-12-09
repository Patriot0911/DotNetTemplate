using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace DotNetBase.Persistence.Helpers
{
    public class JwtAuthOptions(IConfiguration configuration)
    {
        private const int MinSecretBytes = 32;

        public string Issuer => configuration["JWT:Issuer"] ?? "DotNetBase";

        public TimeSpan AccessTokenLifetime =>
            TimeSpan.FromMinutes(configuration.GetValue("JWT:AccessTokenMinutes", 15));

        public TimeSpan RefreshTokenLifetime =>
            TimeSpan.FromDays(configuration.GetValue("JWT:RefreshTokenDays", 14));

        // When true, every request checks that the token's session (sid) is not revoked. Costs one DB query.
        public bool ValidateSession => configuration.GetValue("JWT:ValidateSession", false);

        public SymmetricSecurityKey GetSymmetricSecurityKey()
        {
            var secret = configuration["JWT:Secret"];
            if (string.IsNullOrEmpty(secret))
                throw new InvalidOperationException("JWT:Secret is not configured");

            var bytes = Encoding.UTF8.GetBytes(secret);
            if (bytes.Length < MinSecretBytes)
                throw new InvalidOperationException($"JWT:Secret must be at least {MinSecretBytes} bytes");

            return new SymmetricSecurityKey(bytes);
        }

        public TokenValidationParameters GetValidationParameters() => new()
        {
            ValidateIssuer = true,
            ValidIssuer = Issuer,
            ValidateAudience = false,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromSeconds(30),
            IssuerSigningKey = GetSymmetricSecurityKey(),
            NameClaimType = AuthClaims.Name,
            RoleClaimType = AuthClaims.Role
        };
    }
}
