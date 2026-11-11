using Microsoft.Extensions.Logging;
using Pharmacy.Application.Auth;
using Pharmacy.Application.Notifications.Senders;
using Pharmacy.Domain.Notifications;

namespace Pharmacy.Infrastructure.Notifications;

public class EmailNotificationSenderFactory(IUserRepository users, ILogger<EmailNotificationSenderFactory> logger)
    : NotificationSenderFactory
{
    private static readonly HashSet<NotificationType> EmailTypes =
    [
        NotificationType.OrderStatusChanged,
        NotificationType.BackInStock,
        NotificationType.MedicationReminder
    ];

    public override NotificationChannel Channel => NotificationChannel.Email;

    public override bool Supports(NotificationMessage message) => EmailTypes.Contains(message.Type);

    protected override INotificationSender CreateSender() => new LogEmailSender(users, logger);

    private sealed class LogEmailSender(IUserRepository users, ILogger logger) : INotificationSender
    {
        public async Task SendAsync(NotificationMessage message, CancellationToken ct = default)
        {
            var user = await users.GetByIdAsync(message.UserId, ct);
            if (user is null) return;

            logger.LogInformation(
                "EMAIL → {Email} | Тема: {Subject} | {Body}",
                user.Email, message.Title, message.Text);
        }
    }
}
