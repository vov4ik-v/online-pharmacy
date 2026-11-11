using Pharmacy.Domain.Common;

namespace Pharmacy.Domain.Orders.States;

public abstract class OrderState
{
    public abstract OrderStatus Status { get; }

    public virtual bool IsFinal => false;

    public virtual bool CustomerCanCancel => false;

    public abstract IReadOnlyList<OrderAction> AvailableActions(Order order);

    public virtual void Confirm(Order order) => Deny(order, "підтвердити");

    public virtual void StartAssembling(Order order) => Deny(order, "почати збирати");

    public virtual void Ship(Order order) => Deny(order, "передати кур'єру");

    public virtual void MarkDelivered(Order order) => Deny(order, "позначити доставленим");

    public virtual void MarkReadyForPickup(Order order) => Deny(order, "позначити готовим до видачі");

    public virtual void Complete(Order order) => Deny(order, "видати");

    public virtual void Cancel(Order order) => Deny(order, "скасувати");

    protected static void Deny(Order order, string action) =>
        throw new DomainException($"Замовлення у статусі «{OrderStates.DisplayName(order.Status)}» не можна {action}.");

    protected static void RequireMethod(Order order, DeliveryMethod method, string action)
    {
        if (order.Delivery.Method != method) Deny(order, action);
    }
}
