using Pharmacy.Domain.Notifications;

namespace Pharmacy.Application.Notifications.Senders;

public enum NotificationChannel
{
    InApp,
    Email
}

public record NotificationMessage(int UserId, NotificationType Type, string Title, string Text, string? Link = null);

public interface INotificationSender
{
    Task SendAsync(NotificationMessage message, CancellationToken ct = default);
}
