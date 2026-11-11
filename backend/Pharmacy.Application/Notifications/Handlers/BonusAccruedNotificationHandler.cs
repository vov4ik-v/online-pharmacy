using System.Globalization;
using Pharmacy.Application.Events;
using Pharmacy.Application.Notifications.Senders;
using Pharmacy.Domain.Notifications;

namespace Pharmacy.Application.Notifications.Handlers;

public class BonusAccruedNotificationHandler(INotificationDispatcher dispatcher) : IDomainEventHandler<BonusAccruedEvent>
{
    private static readonly CultureInfo Ukrainian = CultureInfo.GetCultureInfo("uk-UA");

    public Task HandleAsync(BonusAccruedEvent e, CancellationToken ct = default) =>
        dispatcher.DispatchAsync(new NotificationMessage(
            e.UserId,
            NotificationType.BonusAccrued,
            $"+{e.Amount.ToString("0.00", Ukrainian)} бонусів",
            $"{e.Reason}. Баланс картки: {e.Balance.ToString("0.00", Ukrainian)} бонусів.",
            "/account"), ct);
}
