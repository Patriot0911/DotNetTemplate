using DotNetBase.Persistence.Helpers;
using Microsoft.AspNetCore.Authentication.JwtBearer;

namespace DotNetBase.WebAPI.Configurations
{
    public static class AuthConfiguration
    {
        public const string RefreshPolicy = "Refresh";

        public static IServiceCollection AddAuth(this IServiceCollection services, IConfiguration configuration)
        {
            var jwtOptions = new JwtAuthOptions(configuration);

            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.RequireHttpsMetadata = false;
                    options.MapInboundClaims = false;
                    options.TokenValidationParameters = jwtOptions.GetValidationParameters();
                });

            services.AddAuthorization(options =>
            {
                options.AddPolicy(RefreshPolicy, policy => policy.RequireClaim("token_type", "refresh"));
            });

            return services;
        }
    }
}
