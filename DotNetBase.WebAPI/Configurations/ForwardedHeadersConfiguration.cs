using Microsoft.AspNetCore.HttpOverrides;

namespace DotNetBase.WebAPI.Configurations
{
    public static class ForwardedHeadersConfiguration
    {
        public const string EnabledKey = "ForwardedHeaders:Enabled";

        // Enable ONLY when the API is reachable exclusively through a reverse proxy that sets X-Forwarded-For.
        // Otherwise clients can spoof their IP and bypass IP-based rate limits.
        public static IServiceCollection AddForwardedHeadersSupport(this IServiceCollection services, IConfiguration configuration)
        {
            if (!configuration.GetValue<bool>(EnabledKey))
                return services;

            services.Configure<ForwardedHeadersOptions>(options =>
            {
                options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
                // Proxy address inside Docker is not known in advance; trust the nearest hop (ForwardLimit = 1).
                options.KnownIPNetworks.Clear();
                options.KnownProxies.Clear();
            });

            return services;
        }

        public static WebApplication UseForwardedHeadersSupport(this WebApplication app)
        {
            if (app.Configuration.GetValue<bool>(EnabledKey))
                app.UseForwardedHeaders();

            return app;
        }
    }
}
