using WebAPI.Application;
using WebAPI.Infrastructure;

namespace WebAPI
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddAppApiDI(this IServiceCollection services)
        {
            services.AddApplicationDI();
            services.AddInfrastructureDI();

            return services;
        }
    }
}