namespace Pharmacy.Domain.Orders;

public enum OrderStatus
{
    New,
    Confirmed,
    Assembling,
    Shipped,
    Delivered,
    Reserved,
    ReadyForPickup,
    Completed,
    Cancelled
}
