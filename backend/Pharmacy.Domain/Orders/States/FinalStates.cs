namespace Pharmacy.Domain.Orders.States;

public sealed class DeliveredState : OrderState
{
    public override OrderStatus Status => OrderStatus.Delivered;
    public override bool IsFinal => true;

    public override IReadOnlyList<OrderAction> AvailableActions(Order order) => [];
}

public sealed class CompletedState : OrderState
{
    public override OrderStatus Status => OrderStatus.Completed;
    public override bool IsFinal => true;

    public override IReadOnlyList<OrderAction> AvailableActions(Order order) => [];
}

public sealed class CancelledState : OrderState
{
    public override OrderStatus Status => OrderStatus.Cancelled;
    public override bool IsFinal => true;

    public override IReadOnlyList<OrderAction> AvailableActions(Order order) => [];
}
