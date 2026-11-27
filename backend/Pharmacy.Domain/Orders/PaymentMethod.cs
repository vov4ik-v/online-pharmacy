namespace Pharmacy.Domain.Orders;

public enum PaymentMethod
{
    CashOnDelivery,
    CardOnDelivery
}

public enum PaymentStatus
{
    Pending,
    Paid,
    Cancelled
}
