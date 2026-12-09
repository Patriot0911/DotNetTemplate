using DotNetBase.Persistence.Interfaces;
using Microsoft.AspNetCore.SignalR;

namespace DotNetBase.WebAPI.Realtime.Filters
{
    // Exposes the connection's user to ICurrentUserService for the scope of every hub call,
    // so Application handlers work the same from controllers and hubs.
    public class HubUserContextFilter : IHubFilter
    {
        public ValueTask<object?> InvokeMethodAsync(
            HubInvocationContext invocationContext,
            Func<HubInvocationContext, ValueTask<object?>> next)
        {
            SetPrincipal(invocationContext.ServiceProvider, invocationContext.Context);
            return next(invocationContext);
        }

        public Task OnConnectedAsync(HubLifetimeContext context, Func<HubLifetimeContext, Task> next)
        {
            SetPrincipal(context.ServiceProvider, context.Context);
            return next(context);
        }

        public Task OnDisconnectedAsync(
            HubLifetimeContext context,
            Exception? exception,
            Func<HubLifetimeContext, Exception?, Task> next)
        {
            SetPrincipal(context.ServiceProvider, context.Context);
            return next(context, exception);
        }

        private static void SetPrincipal(IServiceProvider services, HubCallerContext context) =>
            services.GetRequiredService<ICurrentPrincipalAccessor>().SetPrincipal(context.User);
    }
}
