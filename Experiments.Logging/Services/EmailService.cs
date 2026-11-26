using Serilog;

namespace Experiments.Logging.Services;

public static class EmailService
{
    public static void SendEmail(string to, string subject)
    {
        Log.Information("SendEmail => Sending email to {Recipient} with subject: {EmailSubject}",
            to, subject);

        try
        {
            Log.Debug("SendEmail => Building email message");
            Log.Information("SendEmail => Email sent successfully to {Recipient}", to);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "SendEmail => Failed to send email to {Recipient}", to);
            throw;
        }
    }
}
