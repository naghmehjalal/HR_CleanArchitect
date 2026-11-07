using Core.Application.IServices.SecurityManager;
using Infrastructure.Identity.AspNetIdentity;
using Infrastructure.Identity.Context;
using Infrastructure.Identity.SecurityManager;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Identity;

public static class DependencyInjection
{
    public static IServiceCollection AddIdentityServices(this IServiceCollection services
        , IConfiguration configuration)
    {
        services.AddDbContext<SecurityContext>(options =>
        {
            options.UseSqlServer(configuration.GetConnectionString("AppConnectionString"),
                    b => b.MigrationsAssembly(typeof(SecurityContext).Assembly.FullName));
        });

        //services.AddIdentity<ApplicationUser, ApplicationRole>()
        //         .AddEntityFrameworkStores<SecurityContext>()
        //         .AddDefaultTokenProviders();

        services.AddIdentity<ApplicationUser, ApplicationRole>(options =>
        {
            options.Password.RequireDigit = false;
            options.Password.RequireLowercase = false;
            options.Password.RequireUppercase = false;
            options.Password.RequiredUniqueChars = 0;
            options.User.RequireUniqueEmail = true;
            options.User.AllowedUserNameCharacters =
                 "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._";
            options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
        })
        .AddEntityFrameworkStores<SecurityContext>()
        .AddDefaultTokenProviders();

        services.AddHttpContextAccessor();

        //services.AddScoped<ISecurityService, SecurityService>();
        services.AddScoped<ICurrentUserService, CurrentUserService>();
        return services;
    }
}
