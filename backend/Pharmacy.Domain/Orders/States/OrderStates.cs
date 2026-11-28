namespace Pharmacy.Domain.Orders.States;

public static class OrderStates
{
    private static readonly IReadOnlyDictionary<OrderStatus, OrderState> States = new OrderState[]
    {
        new NewState(),
        new ConfirmedState(),
        new ShippedState(),
        new ReadyForPickupState(),
        new CompletedState(),
        new CancelledState()
    }.ToDictionary(s => s.Status);

    public static OrderState For(OrderStatus status) => States[status];

    public static string DisplayName(OrderStatus status) => status switch
    {
        OrderStatus.New => "Нове",
        OrderStatus.Confirmed => "Підтверджене",
        OrderStatus.Shipped => "Передане кур'єру",
        OrderStatus.ReadyForPickup => "Готове до видачі",
        OrderStatus.Completed => "Виконане",
        OrderStatus.Cancelled => "Скасоване",
        _ => status.ToString()
    };
}
