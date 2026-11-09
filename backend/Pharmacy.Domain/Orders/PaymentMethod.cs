namespace Pharmacy.Domain.Orders;

public enum PaymentMethod
{
    CashOnDelivery,
    Card
}

public enum PaymentStatus
{
    Pending,
    Paid,
    Failed,
    Refunded
}
