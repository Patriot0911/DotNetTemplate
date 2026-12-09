using DotNetBase.Application.Common.Realtime;
using DotNetBase.Application.Features.Auth.Queries.GetCurrentUser;
using DotNetBase.Domain.Models.Auth;
using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace DotNetBase.WebAPI.Realtime.Hubs
{
    // Default application hub (HubRoutes.App). Methods stay thin like controller actions: build message + sender.Send.
    [Authorize]
    public class AppHub(ISender sender) : Hub<IAppClient>
    {
        // Client: `await connection.invoke("GetCurrentUser")`. Also a smoke test of auth + current user in hubs.
        public async Task<UserResponse> GetCurrentUser()
            => await sender.Send(new GetCurrentUserQuery(), Context.ConnectionAborted);
    }
}
