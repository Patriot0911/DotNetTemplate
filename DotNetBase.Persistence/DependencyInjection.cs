using DotNetBase.Persistence.Helpers;
using DotNetBase.Persistence.Interfaces;
using DotNetBase.Persistence.Interfaces.Repositories;
using DotNetBase.Persistence.Repositories;
using DotNetBase.Persistence.Services;
using Microsoft.Extensions.DependencyInjection;

namespace DotNetBase.Persistence
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services)
        {
            services.AddServices();
            services.AddRepositories();

            return services;
        }

        private static void AddRepositories(this IServiceCollection services)
        {
            services.AddScoped<IExampleRepository, ExampleRepository>();
        }

        private static void AddServices(this IServiceCollection services)
        {
            services.AddScoped<ICurrentUserService, CurrentUserService>();
            services.AddSingleton<JwtAuthOptions>();
            services.AddSingleton<JwtTokenService>();

            // Register typed HTTP clients for external APIs here, e.g.:
            // services.AddHttpClient<IExternalApi, ExternalApi>(c => c.BaseAddress = new Uri("https://example.com/api/"));
        }
    }
}
