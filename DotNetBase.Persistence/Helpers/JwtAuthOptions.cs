using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace DotNetBase.Persistence.Helpers
{
    public class JwtAuthOptions(IConfiguration configuration)
    {
        public string Issuer => configuration["JWT:Issuer"] ?? "DotNetBase";

        public string GetKey() =>
            configuration["JWT:Secret"] ?? throw new InvalidOperationException("JWT:Secret is not configured");

        public SymmetricSecurityKey GetSymmetricSecurityKey() =>
            new(Encoding.UTF8.GetBytes(GetKey()));

        public TokenValidationParameters GetValidationParameters() => new()
        {
            ValidateLifetime = true,
            ValidateAudience = false,
            ValidateIssuer = true,
            ClockSkew = TimeSpan.FromSeconds(30),
            ValidIssuer = Issuer,
            IssuerSigningKey = GetSymmetricSecurityKey()
        };
    }
}
