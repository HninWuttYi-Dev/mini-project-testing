using Experiments.FlexibleNotificationService.Core.Interfaces;
using Experiments.FlexibleNotificationService.Core.Models;

namespace Experiments.FlexibleNotificationService.Core.Services;

public class NotificationService : INotificationService
{
    private readonly IEnumerable<INotificationProvider> _providers;

    public NotificationService(IEnumerable<INotificationProvider> providers)
    {
        _providers = providers;
    }

    public async Task<NotificationResult> SendNotificationAsync(NotificationMessage message)
    {
        var provider = _providers.FirstOrDefault(p => p.Type == message.Type);
        if (provider == null)
        {
            return new NotificationResult
            {
                Success = false,
                Message = $"Notification channel '{message.Type}' is not supported."
            };
        }

        return await provider.SendAsync(message);
    }
}
