using Experiments.FlexibleNotificationService.Core.Enums;
using Experiments.FlexibleNotificationService.Core.Models;

namespace Experiments.FlexibleNotificationService.Core.Interfaces;

public interface INotificationProvider
{
    NotificationType Type { get; }
    Task<NotificationResult> SendAsync(NotificationMessage message);
}
