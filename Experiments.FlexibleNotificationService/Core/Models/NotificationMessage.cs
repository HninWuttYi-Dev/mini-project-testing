using Experiments.FlexibleNotificationService.Core.Enums;

namespace Experiments.FlexibleNotificationService.Core.Models;

public class NotificationMessage
{
    public NotificationType Type { get; set; }
    public string To { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
}
