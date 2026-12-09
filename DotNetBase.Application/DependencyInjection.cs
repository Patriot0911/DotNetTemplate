using Mediator;
using Microsoft.Extensions.DependencyInjection;
using FluentValidation;
using DotNetBase.Application.Common.Auth;
using DotNetBase.Application.Common.Processors;

namespace DotNetBase.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            var assembly = typeof(DependencyInjection).Assembly;

            services.AddScoped(typeof(IPipelineBehavior<,>), typeof(ValidationPreProcessor<,>));
            services.AddMediator(c => c.ServiceLifetime = ServiceLifetime.Scoped);

            services.AddValidatorsFromAssembly(assembly, includeInternalTypes: true);

            services.AddScoped<IAuthTokenIssuer, AuthTokenIssuer>();

            return services;
        }
    }
}
