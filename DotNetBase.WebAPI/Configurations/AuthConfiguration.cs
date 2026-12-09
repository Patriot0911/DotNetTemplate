using DotNetBase.Persistence.Helpers;
using DotNetBase.Persistence.Interfaces.Repositories;
using DotNetBase.WebAPI.Realtime;
using Microsoft.AspNetCore.Authentication.JwtBearer;

namespace DotNetBase.WebAPI.Configurations
{
    public static class AuthConfiguration
    {
        private const string HubAccessTokenQueryKey = "access_token";

        public static IServiceCollection AddAuth(this IServiceCollection services, IConfiguration configuration)
        {
            var jwtOptions = new JwtAuthOptions(configuration);

            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.RequireHttpsMetadata = false;
                    options.MapInboundClaims = false;
                    options.TokenValidationParameters = jwtOptions.GetValidationParameters();

                    var events = new JwtBearerEvents
                    {
                        // Browsers cannot set headers on WebSocket / SSE requests, so SignalR clients send the token
                        // as `?access_token=`. Accepted only for hub routes.
                        OnMessageReceived = context =>
                        {
                            var accessToken = context.Request.Query[HubAccessTokenQueryKey];
                            if (!string.IsNullOrEmpty(accessToken) && context.HttpContext.Request.Path.StartsWithSegments(HubRoutes.Prefix))
                            {
                                context.Token = accessToken;
                            }

                            return Task.CompletedTask;
                        }
                    };

                    if (jwtOptions.ValidateSession)
                    {
                        // Makes logout / revocation effective immediately instead of after the access token expires.
                        // For hubs: checked when the connection is established.
                        events.OnTokenValidated = async context =>
                        {
                            var sid = context.Principal?.FindFirst(AuthClaims.SessionId)?.Value;
                            var repository = context.HttpContext.RequestServices.GetRequiredService<IRefreshTokenRepository>();

                            if (!Guid.TryParse(sid, out var sessionId)
                                || !await repository.IsSessionActiveAsync(sessionId, DateTime.UtcNow, context.HttpContext.RequestAborted))
                            {
                                context.Fail("Session has been revoked.");
                            }
                        };
                    }

                    options.Events = events;
                });

            services.AddAuthorization();

            return services;
        }
    }
}
