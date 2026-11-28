using System.Globalization;
using Pharmacy.Application.Events;
using Pharmacy.Domain.Notifications;

namespace Pharmacy.Application.Notifications.Handlers;

public class BonusAccruedNotificationHandler(INotificationSender notifications) : IDomainEventHandler<BonusAccruedEvent>
{
    private static readonly CultureInfo Ukrainian = CultureInfo.GetCultureInfo("uk-UA");

    public Task HandleAsync(BonusAccruedEvent e, CancellationToken ct = default) =>
        notifications.SendAsync(new NotificationMessage(
            e.UserId,
            NotificationType.BonusAccrued,
            $"+{e.Amount.ToString("0.00", Ukrainian)} бонусів",
            $"{e.Reason}. Баланс картки: {e.Balance.ToString("0.00", Ukrainian)} бонусів.",
            "/account"), ct);
}
