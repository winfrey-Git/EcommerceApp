using Ecommerce.Application.DependencyInjection;
using Ecommerce.Infrastructure.DependencyInjection;

namespace Ecommerce.Web.DependencyInjection
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddAppDI(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services
                .AddApplicationDI()
                .AddInfrastructureDI(configuration);

            return services;
        }
    }
}