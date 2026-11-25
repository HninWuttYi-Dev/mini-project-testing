using Experiments.FlexibleNotificationService.Core.Enums;
using Experiments.FlexibleNotificationService.Core.Interfaces;
using Experiments.FlexibleNotificationService.Core.Models;

namespace Experiments.FlexibleNotificationService.Providers.Sms;

public class SMSNotificationProvider : INotificationProvider
{
    public NotificationType Type => NotificationType.Sms;

    public async Task<NotificationResult> SendAsync(NotificationMessage message)
    {
        try
        {
            Console.WriteLine($"Simulated: SMS sent to {message.To} with message '{message.Body}'");
            return await Task.FromResult(new NotificationResult
            {
                Success = true,
                Message = $"SMS sent to {message.To}"
            });
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error sending SMS: {ex.Message}");
            return new NotificationResult
            {
                Success = false,
                Message = $"Failed to send SMS: {ex.Message}"
            };
        }
    }
}
