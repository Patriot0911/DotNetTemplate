using DotNetBase.Persistence.Helpers;
using DotNetBase.Persistence.Interfaces;
using Microsoft.AspNetCore.Http;

namespace DotNetBase.Persistence.Services
{
    public class CurrentUserService(IHttpContextAccessor httpContextAccessor) : ICurrentUserService
    {
        private string? Claim(string type) =>
            httpContextAccessor.HttpContext?.User?.FindFirst(type)?.Value;

        public int? UserId =>
            int.TryParse(Claim(AuthClaims.UserId), out var id) ? id : null;

        public string? Email => Claim(AuthClaims.Email);

        public string? DisplayName => Claim(AuthClaims.Name);

        public Guid? SessionId =>
            Guid.TryParse(Claim(AuthClaims.SessionId), out var sid) ? sid : null;
    }
}
