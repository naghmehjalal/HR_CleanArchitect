using Core.Application.IServices.SecurityManager;
using Infrastructure.Identity.AspNetIdentity;
using Infrastructure.Identity.Context;
using Infrastructure.Identity.PersianTranslation;
using Infrastructure.Identity.SecurityManager;
using Infrastructure.Identity.Seed;
using Infrastructure.Identity.Settings;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

namespace Infrastructure.Identity;

public static class DependencyInjection
{
    public static IServiceCollection AddIdentityServices(this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<SecurityContext>(options =>
        {
            options.UseSqlServer(configuration.GetConnectionString("AppConnectionString"),
                b =>
                {
                    b.MigrationsAssembly(typeof(SecurityContext).Assembly.FullName);
                    b.MigrationsHistoryTable("__EFMigrationsHistory_Identity");
                });
        });

        services.AddIdentityCore<ApplicationUser>(options =>
        {
            // Password
            options.Password.RequiredLength = 8;
            options.Password.RequireDigit = false;
            options.Password.RequireLowercase = false;
            options.Password.RequireUppercase = false;
            options.Password.RequireNonAlphanumeric = false;
            options.Password.RequiredUniqueChars = 0;

            // User
            options.User.RequireUniqueEmail = true;
            options.User.AllowedUserNameCharacters =
                "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._";

            // Lockout
            options.Lockout.AllowedForNewUsers = true;
            options.Lockout.MaxFailedAccessAttempts = 5;
            options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);

            // Sign-in (applied by SignInManager.CheckPasswordSignInAsync)
            options.SignIn.RequireConfirmedEmail = true;
        })
            .AddRoles<ApplicationRole>()
            .AddEntityFrameworkStores<SecurityContext>()
            .AddSignInManager()
            .AddErrorDescriber<PersianIdentityErrorDescriber>()
            .AddDefaultTokenProviders();

        // Lifetime of email-confirmation / password-reset tokens
        services.Configure<DataProtectionTokenProviderOptions>(o =>
            o.TokenLifespan = TimeSpan.FromHours(24));

        services.AddHttpContextAccessor();

        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IRoleService, RoleService>();
        services.AddScoped<IdentitySeeder>();
        services.Configure<JwtSettings>(configuration.GetSection(JwtSettings.SectionName));
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<IAuthenticationService, AuthenticationService>();
        services.AddScoped<IUserRoleService, UserRoleService>();
        services.AddJwtAuthentication(configuration);

        return services;
    }

    private static void AddJwtAuthentication(
    this IServiceCollection services, IConfiguration configuration)
    {
        var jwt = configuration.GetSection(JwtSettings.SectionName).Get<JwtSettings>()
            ?? throw new InvalidOperationException("Jwt section is missing in configuration.");

        if (string.IsNullOrWhiteSpace(jwt.Key) || jwt.Key.Length < 32)
            throw new InvalidOperationException(
                "Jwt:Key must be set (user-secrets) and be at least 32 characters.");

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(o =>
            {
                o.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = jwt.Issuer,
                    ValidateAudience = true,
                    ValidAudience = jwt.Audience,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key)),
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.FromMinutes(1),
                    NameClaimType = ClaimTypes.Name,
                    RoleClaimType = ClaimTypes.Role
                };
            });

        services.AddAuthorization();
    }
}