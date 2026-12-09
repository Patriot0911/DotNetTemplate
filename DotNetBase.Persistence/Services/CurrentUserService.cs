using DotNetBase.Persistence.Helpers;
using DotNetBase.Persistence.Interfaces;

namespace DotNetBase.Persistence.Services
{
    public class CurrentUserService(ICurrentPrincipalAccessor principalAccessor) : ICurrentUserService
    {
        private string? Claim(string type) =>
            principalAccessor.Principal?.FindFirst(type)?.Value;

        public int? UserId =>
            int.TryParse(Claim(AuthClaims.UserId), out var id) ? id : null;

        public string? Email => Claim(AuthClaims.Email);

        public string? DisplayName => Claim(AuthClaims.Name);

        public Guid? SessionId =>
            Guid.TryParse(Claim(AuthClaims.SessionId), out var sid) ? sid : null;
    }
}
