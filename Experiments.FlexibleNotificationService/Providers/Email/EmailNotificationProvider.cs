using System.Net;
using System.Net.Mail;
using Experiments.FlexibleNotificationService.Core.Enums;
using Experiments.FlexibleNotificationService.Core.Interfaces;
using Experiments.FlexibleNotificationService.Core.Models;

namespace Experiments.FlexibleNotificationService.Providers.Email;

public class EmailNotificationProvider : INotificationProvider
{
    private readonly IConfiguration _config;

    public EmailNotificationProvider(IConfiguration config)
    {
        _config = config;
    }

    public NotificationType Type => NotificationType.Email;

    public async Task<NotificationResult> SendAsync(NotificationMessage message)
    {
        var host = _config["SMTP_HOST"] ?? _config["Smtp:Host"];
        var portValue = _config["SMTP_PORT"] ?? _config["Smtp:Port"];
        var secureValue = _config["SMTP_SECURE"] ?? _config["Smtp:Secure"];
        var user = _config["SMTP_USER"] ?? _config["Smtp:User"];
        var pass = _config["SMTP_PASS"] ?? _config["Smtp:Pass"];
        var from = _config["SMTP_FROM"] ?? _config["Smtp:From"] ?? user;

        if (string.IsNullOrWhiteSpace(host) || string.IsNullOrWhiteSpace(user) || string.IsNullOrWhiteSpace(pass))
        {
            return new NotificationResult
            {
                Success = false,
                Message = "SMTP configuration is missing. Set SMTP_HOST, SMTP_USER, and SMTP_PASS in .env or appsettings.Development.json."
            };
        }

        var port = int.TryParse(portValue, out var parsedPort) ? parsedPort : 587;
        // Port 587 requires STARTTLS (EnableSsl = true in System.Net.Mail) even when SMTP_SECURE=false.
        var enableSsl = port == 587 || port == 465 || (bool.TryParse(secureValue, out var secure) && secure);

        try
        {
            using var client = new SmtpClient(host, port)
            {
                Credentials = new NetworkCredential(user, pass),
                EnableSsl = enableSsl
            };

            using var mail = new MailMessage(from!, message.To, message.Subject, message.Body);
            await client.SendMailAsync(mail);

            return new NotificationResult
            {
                Success = true,
                Message = $"Email sent to {message.To}"
            };
        }
        catch (Exception ex)
        {
            return new NotificationResult
            {
                Success = false,
                Message = $"Failed to send email: {ex.Message}"
            };
        }
    }
}
