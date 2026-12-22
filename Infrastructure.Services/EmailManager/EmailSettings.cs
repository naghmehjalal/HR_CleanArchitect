namespace Infrastructure.Services.EmailManager;

public class EmailSettings
{
    public required string SmtpServer { get; set; }
    public int SmtpPort { get; set; }
    public required string SmtpUser { get; set; }
    public required string SmtpPass { get; set; }
    public string FromName { get; set; } = "HR System";
}