namespace DotNetBase.WebAPI.Configurations
{
    public static class AutoMapperConfiguration
    {
        public static IServiceCollection AddAutoMapperProfiles(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddAutoMapper(cfg =>
            {
                cfg.LicenseKey = configuration["AutoMapper:Key"];
            }, typeof(DotNetBase.Application.DependencyInjection).Assembly);

            return services;
        }
    }
}
