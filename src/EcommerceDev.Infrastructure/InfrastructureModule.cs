using EcommerceDev.Infrastructure.Persistence;
using Microsoft.Extensions.DependencyInjection;

namespace EcommerceDev.Infrastructure
{
    public static class InfrastructureModule
    {
        extension(IServiceCollection services)
        {
            public IServiceCollection AddInfrastructure()
            {
                services.AddData();
                return services;
            }

            private IServiceCollection AddData()
            {
                services.AddDbContext<EcommerceDbContext>();
                return services;
            }
        }
    }
}

