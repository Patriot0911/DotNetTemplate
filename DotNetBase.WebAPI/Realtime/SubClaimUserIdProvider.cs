using DotNetBase.Persistence.Helpers;
using Microsoft.AspNetCore.SignalR;

namespace DotNetBase.WebAPI.Realtime
{
    // The default provider reads ClaimTypes.NameIdentifier, which never exists here (MapInboundClaims = false).
    // Maps Context.UserIdentifier / Clients.User(id) to the `sub` claim (user id).
    public class SubClaimUserIdProvider : IUserIdProvider
    {
        public string? GetUserId(HubConnectionContext connection) =>
            connection.User?.FindFirst(AuthClaims.UserId)?.Value;
    }
}
