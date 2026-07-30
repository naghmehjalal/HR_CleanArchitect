//using Core.Application.Common.Settings;
using Core.Application.IServices.EmailManager;
using Infrastructure.Services.EmailManager;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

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
