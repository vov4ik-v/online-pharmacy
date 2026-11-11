using Pharmacy.Application.Common;
using Pharmacy.Application.Events;
using Pharmacy.Application.Notifications.Senders;
using Pharmacy.Domain.Notifications;

namespace Pharmacy.Application.Subscriptions;

public class BackInStockNotificationHandler(
    ISubscriptionRepository subscriptions,
    INotificationDispatcher dispatcher,
    IUnitOfWork unitOfWork) : IDomainEventHandler<ProductBackInStockEvent>
{
    public async Task HandleAsync(ProductBackInStockEvent e, CancellationToken ct = default)
    {
        var matching = (await subscriptions.GetActiveForProductAsync(e.ProductId, ct))
            .Where(s => s.Matches(e.ProductId, e.PharmacyId))
            .ToList();
        if (matching.Count == 0) return;

        foreach (var subscription in matching)
        {
            subscription.MarkNotified();
            await dispatcher.DispatchAsync(new NotificationMessage(
                subscription.UserId,
                NotificationType.BackInStock,
                $"«{e.ProductName}» знову в наявності",
                $"{e.PharmacyName}: доступно {e.Available} шт. Встигніть замовити!",
                $"/products/{e.ProductId}"), ct);
        }

        await unitOfWork.SaveChangesAsync(ct);
    }
}
