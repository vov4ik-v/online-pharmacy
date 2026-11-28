using Pharmacy.Application.Common;
using Pharmacy.Domain.Notifications;

namespace Pharmacy.Application.Notifications;

public record NotificationMessage(int UserId, NotificationType Type, string Title, string Text, string? Link = null);

public interface INotificationSender
{
    Task SendAsync(NotificationMessage message, CancellationToken ct = default);
}

public class NotificationSender(INotificationRepository notifications, IUnitOfWork unitOfWork) : INotificationSender
{
    public async Task SendAsync(NotificationMessage message, CancellationToken ct = default)
    {
        await notifications.AddAsync(
            Notification.Create(message.UserId, message.Type, message.Title, message.Text, message.Link), ct);
        await unitOfWork.SaveChangesAsync(ct);
    }
}
