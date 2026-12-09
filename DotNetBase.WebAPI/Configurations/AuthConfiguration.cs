using DotNetBase.Persistence.Helpers;
using DotNetBase.Persistence.Interfaces.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;

namespace DotNetBase.WebAPI.Configurations
{
    public static class AuthConfiguration
    {
        public static IServiceCollection AddAuth(this IServiceCollection services, IConfiguration configuration)
        {
            var jwtOptions = new JwtAuthOptions(configuration);

            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.RequireHttpsMetadata = false;
                    options.MapInboundClaims = false;
                    options.TokenValidationParameters = jwtOptions.GetValidationParameters();

                    if (jwtOptions.ValidateSession)
                    {
                        // Makes logout / revocation effective immediately instead of after the access token expires.
                        options.Events = new JwtBearerEvents
                        {
                            OnTokenValidated = async context =>
                            {
                                var sid = context.Principal?.FindFirst(AuthClaims.SessionId)?.Value;
                                var repository = context.HttpContext.RequestServices.GetRequiredService<IRefreshTokenRepository>();

                                if (!Guid.TryParse(sid, out var sessionId)
                                    || !await repository.IsSessionActiveAsync(sessionId, DateTime.UtcNow, context.HttpContext.RequestAborted))
                                {
                                    context.Fail("Session has been revoked.");
                                }
                            }
                        };
                    }
                });

            services.AddAuthorization();

            return services;
        }
    }
}
