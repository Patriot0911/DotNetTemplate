using System.IdentityModel.Tokens.Jwt;

namespace DotNetBase.Persistence.Helpers
{
    // Claim names used in access tokens (inbound claim mapping is disabled, so they arrive unchanged).
    public static class AuthClaims
    {
        public const string UserId = JwtRegisteredClaimNames.Sub;
        public const string Email = JwtRegisteredClaimNames.Email;
        public const string Name = JwtRegisteredClaimNames.Name;
        public const string SessionId = JwtRegisteredClaimNames.Sid;
        public const string TokenId = JwtRegisteredClaimNames.Jti;
        public const string Role = "role";
    }
}
