using Core.Application.IServices.EmailManager;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Services.EmailManager;

public static class EmailConfig
{
    public static IServiceCollection RegisterEmailManager(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<EmailSettings>(
            configuration.GetSection(nameof(EmailSettings))
        );

        services.AddTransient<IEmailService, EmailService>();

        return services;
    }
}
