using DotNetBase.Persistence.Interfaces;
using Microsoft.AspNetCore.Http;

namespace DotNetBase.Persistence.Services
{
    public class CurrentUserService(IHttpContextAccessor httpContextAccessor) : ICurrentUserService
    {
        public string? DisplayName =>
            httpContextAccessor.HttpContext?.User?.FindFirst("displayName")?.Value;

        public int? UserId =>
            int.TryParse(httpContextAccessor.HttpContext?.User?.FindFirst("userId")?.Value, out var id) ? id : null;
    }
}
