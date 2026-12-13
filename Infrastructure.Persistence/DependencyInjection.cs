using Core.Application.Contracts;
using Core.Application.Contracts.Persistence;
using Infrastructure.Persistence.Context;
using Infrastructure.Persistence.Repositories;
using Infrastructure.Persistence.Repositories.HRManager;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Persistence;

public static class DependencyInjection
{
    public static IServiceCollection AddPersistence(this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<PersistenceContext>(options =>
        {
            options.UseSqlServer(configuration.GetConnectionString("AppConnectionString"),
                    b => b.MigrationsAssembly(typeof(PersistenceContext).Assembly.FullName));
        });

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
        //-----------------------------
        services.AddScoped<IDegreeRepository, DegreeRepository>();
        services.AddScoped<IDepartmentRepository, DepartmentRepository>();
        services.AddScoped<IEducationRepository, EducationRepository>();
        services.AddScoped<IEmployeePositionRepository, EmployeePositionRepository>();
        services.AddScoped<IEmployeeRepository, EmployeeRepository>();
        services.AddScoped<ILeaveRequestRepository, LeaveRequestRepository>();
        services.AddScoped<ILeaveTypeRepository, LeaveTypeRepository>();
        services.AddScoped<IPositionRepository, PositionRepository>();
        services.AddScoped<IEmployeeEducationRepository, EmployeeEducationRepository>();
        //-----------------------------
        return services;
    }
}
//using System.Reflection;
//using Core.Application.Contracts;
//using Core.Application.Contracts.Persistence;
//using Infrastructure.Persistence.Context;
//using Infrastructure.Persistence.Repositories;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.Extensions.Configuration;
//using Microsoft.Extensions.DependencyInjection;

//namespace Infrastructure.Persistence;

//public static class DependencyInjection
//{
//    public static IServiceCollection AddPersistence(this IServiceCollection services,
//        IConfiguration configuration)
//    {
//        services.AddDbContext<PersistenceContext>(options =>
//        {
//            options.UseSqlServer(configuration.GetConnectionString("AppConnectionString"),
//                b => b.MigrationsAssembly(typeof(PersistenceContext).Assembly.FullName));
//        });

//        services.AddScoped<IUnitOfWork, UnitOfWork>();
//        services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

//        services.AddRepositories();

//        return services;
//    }

//    private static IServiceCollection AddRepositories(this IServiceCollection services)
//    {
//        var implementations = typeof(GenericRepository<>).Assembly
//            .GetTypes()
//            .Where(t => t is { IsClass: true, IsAbstract: false, IsGenericTypeDefinition: false }
//                        && t.Name.EndsWith("Repository"));

//        foreach (var impl in implementations)
//        {
//            var contracts = impl.GetInterfaces()
//                .Where(i => i.Name.EndsWith("Repository")
//                            && !i.IsGenericType
//                            && i.Namespace == typeof(IDegreeRepository).Namespace);

//            foreach (var contract in contracts)
//                services.AddScoped(contract, impl);
//        }

//        return services;
//    }
//}

