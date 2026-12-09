using System.Security.Claims;

namespace DotNetBase.Persistence.Interfaces
{
    // Scoped source of the current user's principal.
    // HTTP requests: HttpContext.User. SignalR hub invocations: the connection's user, set by a hub filter
    // (IHttpContextAccessor is unreliable inside hubs).
    public interface ICurrentPrincipalAccessor
    {
        ClaimsPrincipal? Principal { get; }

        void SetPrincipal(ClaimsPrincipal? principal);
    }
}
