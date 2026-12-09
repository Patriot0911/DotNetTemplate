using System.Text.Json.Serialization;
using DotNetBase.WebAPI.Realtime;
using DotNetBase.WebAPI.Realtime.Filters;
using DotNetBase.WebAPI.Realtime.Hubs;
using Microsoft.AspNetCore.SignalR;

namespace DotNetBase.WebAPI.Configurations
{
    public static class RealtimeConfiguration
    {
        public static IServiceCollection AddRealtime(this IServiceCollection services, IConfiguration configuration, IHostEnvironment environment)
        {
            var section = configuration.GetSection("Realtime");
            var keepAlive = TimeSpan.FromSeconds(section.GetValue("KeepAliveIntervalSeconds", 15));
            var clientTimeout = TimeSpan.FromSeconds(section.GetValue("ClientTimeoutIntervalSeconds", 30));

            // The client must hear from the server within its timeout; SignalR recommends timeout >= 2 x keep-alive.
            if (clientTimeout < keepAlive * 2)
                throw new InvalidOperationException("Realtime:ClientTimeoutIntervalSeconds must be at least twice Realtime:KeepAliveIntervalSeconds");

            services.AddSingleton<IUserIdProvider, SubClaimUserIdProvider>();
            services.AddSingleton<HubExceptionFilter>();
            services.AddSingleton<HubUserContextFilter>();

            services.AddSignalR(options =>
                {
                    options.EnableDetailedErrors = environment.IsDevelopment();
                    options.KeepAliveInterval = keepAlive;
                    options.ClientTimeoutInterval = clientTimeout;
                    options.MaximumReceiveMessageSize = section.GetValue<long>("MaximumReceiveMessageSizeBytes", 32 * 1024);
                    options.MaximumParallelInvocationsPerClient = section.GetValue("MaximumParallelInvocationsPerClient", 1);

                    // First added = outermost.
                    options.AddFilter<HubExceptionFilter>();
                    options.AddFilter<HubUserContextFilter>();
                })
                .AddJsonProtocol(options =>
                    options.PayloadSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

            return services;
        }

        public static IEndpointRouteBuilder MapRealtimeHubs(this IEndpointRouteBuilder endpoints)
        {
            endpoints.MapAppHub<AppHub>(HubRoutes.App);

            return endpoints;
        }

        // Common options for every hub. Pattern MUST start with HubRoutes.Prefix.
        private static void MapAppHub<THub>(this IEndpointRouteBuilder endpoints, string pattern) where THub : Hub
        {
            if (!pattern.StartsWith(HubRoutes.Prefix + "/", StringComparison.Ordinal))
                throw new InvalidOperationException($"Hub route '{pattern}' must start with '{HubRoutes.Prefix}/'");

            endpoints.MapHub<THub>(pattern, options =>
            {
                // Close the connection when the access token expires; the client reconnects with a fresh token.
                options.CloseOnAuthenticationExpiration = true;
            });
        }
    }
}
