namespace Pharmacy.Domain.Orders;

public enum OrderAction
{
    Confirm,
    Ship,
    MarkReadyForPickup,
    Complete,
    Cancel
}
