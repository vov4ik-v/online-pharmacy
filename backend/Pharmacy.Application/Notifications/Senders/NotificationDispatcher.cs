using Microsoft.Extensions.Logging;

namespace Pharmacy.Application.Notifications.Senders;

public interface INotificationDispatcher
{
    Task DispatchAsync(NotificationMessage message, CancellationToken ct = default);
}

public class NotificationDispatcher(
    IEnumerable<NotificationSenderFactory> factories,
    ILogger<NotificationDispatcher> logger) : INotificationDispatcher
{
    public async Task DispatchAsync(NotificationMessage message, CancellationToken ct = default)
    {
        foreach (var factory in factories)
        {
            try
            {
                await factory.SendAsync(message, ct);
            }
            catch (Exception e) when (e is not OperationCanceledException)
            {
                logger.LogError(e, "Канал {Channel} не надіслав сповіщення користувачу {UserId}", factory.Channel, message.UserId);
            }
        }
    }
}
