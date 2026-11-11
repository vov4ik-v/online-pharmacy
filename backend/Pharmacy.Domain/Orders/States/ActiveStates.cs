namespace Pharmacy.Domain.Orders.States;

public sealed class NewState : OrderState
{
    public override OrderStatus Status => OrderStatus.New;
    public override bool CustomerCanCancel => true;

    public override IReadOnlyList<OrderAction> AvailableActions(Order order) => [OrderAction.Confirm, OrderAction.Cancel];

    public override void Confirm(Order order) =>
        order.MoveTo(order.Delivery.Method == DeliveryMethod.Pickup ? OrderStatus.Reserved : OrderStatus.Confirmed);

    public override void Cancel(Order order) => order.MoveTo(OrderStatus.Cancelled);
}

public sealed class ConfirmedState : OrderState
{
    public override OrderStatus Status => OrderStatus.Confirmed;
    public override bool CustomerCanCancel => true;

    public override IReadOnlyList<OrderAction> AvailableActions(Order order) => [OrderAction.StartAssembling, OrderAction.Cancel];

    public override void StartAssembling(Order order) => order.MoveTo(OrderStatus.Assembling);

    public override void Cancel(Order order) => order.MoveTo(OrderStatus.Cancelled);
}

public sealed class AssemblingState : OrderState
{
    public override OrderStatus Status => OrderStatus.Assembling;

    public override IReadOnlyList<OrderAction> AvailableActions(Order order) => [OrderAction.Ship, OrderAction.Cancel];

    public override void Ship(Order order) => order.MoveTo(OrderStatus.Shipped);

    public override void Cancel(Order order) => order.MoveTo(OrderStatus.Cancelled);
}

public sealed class ShippedState : OrderState
{
    public override OrderStatus Status => OrderStatus.Shipped;

    public override IReadOnlyList<OrderAction> AvailableActions(Order order) => [OrderAction.MarkDelivered];

    public override void MarkDelivered(Order order) => order.MoveTo(OrderStatus.Delivered);
}

public sealed class ReservedState : OrderState
{
    public override OrderStatus Status => OrderStatus.Reserved;
    public override bool CustomerCanCancel => true;

    public override IReadOnlyList<OrderAction> AvailableActions(Order order) => [OrderAction.MarkReadyForPickup, OrderAction.Cancel];

    public override void MarkReadyForPickup(Order order)
    {
        RequireMethod(order, DeliveryMethod.Pickup, "позначити готовим до видачі");
        order.MoveTo(OrderStatus.ReadyForPickup);
    }

    public override void Cancel(Order order) => order.MoveTo(OrderStatus.Cancelled);
}

public sealed class ReadyForPickupState : OrderState
{
    public override OrderStatus Status => OrderStatus.ReadyForPickup;

    public override IReadOnlyList<OrderAction> AvailableActions(Order order) => [OrderAction.Complete, OrderAction.Cancel];

    public override void Complete(Order order) => order.MoveTo(OrderStatus.Completed);

    public override void Cancel(Order order) => order.MoveTo(OrderStatus.Cancelled);
}
