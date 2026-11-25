using Experiments.FlexibleNotificationService.Core.Models;

namespace Experiments.FlexibleNotificationService.Core.Interfaces;

public interface INotificationService
{
    Task<NotificationResult> SendNotificationAsync(NotificationMessage message);
}
