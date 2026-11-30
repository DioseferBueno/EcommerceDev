using EcommerceDev.Application.Common;
using Microsoft.Extensions.DependencyInjection;

namespace EcommerceDev.Application
{
    public static class ApplicationModule
    {
        extension(IServiceCollection services)
        {
            public IServiceCollection AddApplication()
            {
                services.AddHandlers();
                return services;
            }

            private IServiceCollection AddHandlers()
            {
                services.Scan(s => s.FromAssemblies(typeof(ApplicationModule).Assembly) // pegando todas as classes do assembly atual (ApplicationModule)
                 .AddClasses(c => c.AssignableTo(typeof(IHandler<,>))) // filtrando apenas as classes que implementam a interface IHandler<,>
                 .AsImplementedInterfaces()
                 .WithTransientLifetime()
                );
                return services;
            }
        }
    }
}
