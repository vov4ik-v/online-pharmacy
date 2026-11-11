using Pharmacy.Application.Common;
using Pharmacy.Domain.Notifications;

namespace Pharmacy.Application.Notifications.Senders;

public class InAppNotificationSenderFactory(INotificationRepository notifications, IUnitOfWork unitOfWork)
    : NotificationSenderFactory
{
    public override NotificationChannel Channel => NotificationChannel.InApp;

    public override bool Supports(NotificationMessage message) => true;

    protected override INotificationSender CreateSender() => new InAppNotificationSender(notifications, unitOfWork);

    private sealed class InAppNotificationSender(INotificationRepository notifications, IUnitOfWork unitOfWork)
        : INotificationSender
    {
        public async Task SendAsync(NotificationMessage message, CancellationToken ct = default)
        {
            await notifications.AddAsync(
                Notification.Create(message.UserId, message.Type, message.Title, message.Text, message.Link), ct);
            await unitOfWork.SaveChangesAsync(ct);
        }
    }
}
