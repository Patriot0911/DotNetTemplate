using DotNetBase.Persistence.Caching;
using DotNetBase.Persistence.Helpers;
using DotNetBase.Persistence.Interfaces;
using DotNetBase.Persistence.Interfaces.Repositories;
using DotNetBase.Persistence.Repositories;
using DotNetBase.Persistence.Services;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DotNetBase.Persistence
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddServices();
            services.AddRepositories();
            services.AddCaching(configuration);

            return services;
        }

        private static void AddRepositories(this IServiceCollection services)
        {
            services.AddScoped<IExampleRepository, ExampleRepository>();
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
        }

        // L1 in-process + L2 Redis via HybridCache. Without ConnectionStrings:Redis the cache is in-process only.
        private static void AddCaching(this IServiceCollection services, IConfiguration configuration)
        {
            var redisConnection = configuration.GetConnectionString("Redis");
            if (!string.IsNullOrWhiteSpace(redisConnection))
            {
                services.AddStackExchangeRedisCache(options =>
                {
                    options.Configuration = redisConnection;
                    options.InstanceName = configuration["Caching:KeyPrefix"] ?? "dotnetbase:";
                });
            }

            services.AddHybridCache(options =>
            {
                options.MaximumPayloadBytes = configuration.GetValue("Caching:MaximumPayloadBytes", 1024 * 1024);
                options.DefaultEntryOptions = new HybridCacheEntryOptions
                {
                    Expiration = CachePolicies.Default.Expiration,
                    LocalCacheExpiration = CachePolicies.Default.LocalExpiration
                };
            });

            services.AddSingleton<ICacheService, CacheService>();
        }

        private static void AddServices(this IServiceCollection services)
        {
            services.AddScoped<ICurrentPrincipalAccessor, CurrentPrincipalAccessor>();
            services.AddScoped<ICurrentUserService, CurrentUserService>();
            services.AddSingleton<JwtAuthOptions>();
            services.AddSingleton<IJwtTokenService, JwtTokenService>();
            services.AddSingleton<IPasswordHasher, PasswordHasher>();

            // Register typed HTTP clients for external APIs here, e.g.:
            // services.AddHttpClient<IExternalApi, ExternalApi>(c => c.BaseAddress = new Uri("https://example.com/api/"));
        }
    }
}
