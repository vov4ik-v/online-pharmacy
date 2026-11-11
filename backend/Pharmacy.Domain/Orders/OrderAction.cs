namespace Pharmacy.Domain.Orders;

public enum OrderAction
{
    Confirm,
    StartAssembling,
    Ship,
    MarkDelivered,
    MarkReadyForPickup,
    Complete,
    Cancel
}
