using Microsoft.Extensions.Logging;
using Pharmacy.Application.Events;
using Pharmacy.Application.Orders;
using Pharmacy.Domain.Orders;

namespace Pharmacy.Application.Loyalty;

public class BonusAccrualHandler(
    IOrderRepository orders,
    ILoyaltyRepository loyaltyCards,
    IDomainEventPublisher events,
    ILogger<BonusAccrualHandler> logger) : IDomainEventHandler<OrderStatusChangedEvent>
{
    public async Task HandleAsync(OrderStatusChangedEvent e, CancellationToken ct = default)
    {
        if (e.To is not (OrderStatus.Completed or OrderStatus.Delivered)) return;

        var order = await orders.GetByIdAsync(e.OrderId, ct);
        if (order is null || order.BonusesToAccrue <= 0) return;

        if (await loyaltyCards.HasAccrualForOrderAsync(order.Id, ct))
        {
            logger.LogWarning("Бонуси за замовлення {Order} вже нараховано", order.Number);
            return;
        }

        var card = await loyaltyCards.GetByUserIdAsync(order.UserId, ct: ct);
        if (card is null) return;

        var reason = $"Бонуси за замовлення {order.Number}";
        card.Accrue(order.BonusesToAccrue, reason, order.Id);
        await loyaltyCards.SaveChangesAsync(ct);

        await events.PublishAsync(new BonusAccruedEvent(order.UserId, order.BonusesToAccrue, card.BonusBalance, reason, order.Id), ct);
    }
}
