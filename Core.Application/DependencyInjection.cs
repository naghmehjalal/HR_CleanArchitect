using Application;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Core.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(
                Assembly.GetExecutingAssembly());
        });

        services.AddAutoMapper(
                                cfg => { },
                                typeof(ApplicationAssemblyMarker).Assembly);
        //services.AddAutoMapper(typeof(ApplicationAssemblyMarker).Assembly);
        // services.AddAutoMapper(Assembly.GetExecutingAssembly());
        return services;
    }
}
