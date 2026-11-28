namespace Pharmacy.Domain.Orders;

public enum OrderStatus
{
    New,
    Confirmed,
    Shipped,
    ReadyForPickup,
    Completed,
    Cancelled
}
