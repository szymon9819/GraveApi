using System.Net;
using System.Net.Mail;
using System.Text;

namespace Api.Infra.Email;

public class SmtpEmailDispatcher : IEmailDispatcher
{
    private readonly ILogger<SmtpEmailDispatcher> logger;
    private readonly SmtpSettings _settings;

    public SmtpEmailDispatcher(IConfiguration cfg, ILogger<SmtpEmailDispatcher> logger)
    {
        this.logger = logger;

        _settings = cfg.GetSection("Smtp").Get<SmtpSettings>()!;
    }

    public async Task SendAsync(string to, string subject, string htmlBody, string? from = null,
        CancellationToken ct = default)
    {
        using var msg = new MailMessage
        {
            From = new MailAddress(from ?? _settings.From),
            Subject = subject,
            Body = htmlBody,
            IsBodyHtml = true,
            BodyEncoding = Encoding.UTF8,
            SubjectEncoding = Encoding.UTF8
        };
        msg.To.Add(to);

        using var client = new SmtpClient(_settings.Host, _settings.Port) { EnableSsl = _settings.EnableSsl };

        if (!string.IsNullOrWhiteSpace(_settings.Username))
        {
            client.Credentials = new NetworkCredential(_settings.Username, _settings.Password);
        }

        try
        {
            await client.SendMailAsync(msg, ct);
            logger.LogInformation("Email sent to {To}", to);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to send email to {To}", to);
            throw;
        }
    }

    private sealed class SmtpSettings
    {
        public string Host { get; init; } = default!;
        public int Port { get; init; } = 25;
        public bool EnableSsl { get; init; } = false;
        public string Username { get; init; } = "";
        public string Password { get; init; } = "";
        public string From { get; init; } = "no-reply@example.com";
    }
}
