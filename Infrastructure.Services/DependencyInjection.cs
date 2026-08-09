using Core.Application.IServices.EmailManager;
using Infrastructure.Services.EmailManager;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
namespace Infrastructure.Services;

public static class DependencyInjection
{
    public static IServiceCollection AddServiceServices(this IServiceCollection services
       , IConfiguration configuration)
    {
        services.Configure<EmailSettings>(configuration.GetSection("EmailSettings"));
        services.AddSingleton<IEmailService, EmailService>();
        return services;
    }
}
