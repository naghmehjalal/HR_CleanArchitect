using Core.Application.IServices.EmailManager;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;

namespace Infrastructure.Services.EmailManager;

public class EmailService(IOptions<EmailSettings> options, ILogger<EmailService> logger) : IEmailService
{
    private readonly EmailSettings _settings = options.Value;

    public async Task SendEmailAsync(string email, string subject, string message,
                                     CancellationToken cancellationToken = default)
    {
        var mime = new MimeMessage();
        mime.From.Add(new MailboxAddress(_settings.FromName, _settings.SmtpUser));
        mime.To.Add(new MailboxAddress("", email));
        mime.Subject = subject;
        mime.Body = new TextPart("html") { Text = message };

        using var client = new SmtpClient();
        try
        {
            await client.ConnectAsync(_settings.SmtpServer, _settings.SmtpPort,
                                      SecureSocketOptions.Auto, cancellationToken);
            await client.AuthenticateAsync(_settings.SmtpUser, _settings.SmtpPass, cancellationToken);
            await client.SendAsync(mime, cancellationToken);
            await client.DisconnectAsync(true, cancellationToken);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogError(ex, "Failed to send email to {Email}", email);
            throw;
        }
    }
}