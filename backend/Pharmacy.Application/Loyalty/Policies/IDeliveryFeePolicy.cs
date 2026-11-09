namespace Pharmacy.Application.Loyalty.Policies;

public interface IDeliveryFeePolicy
{
    decimal BaseFee { get; }
    decimal? FreeDeliveryFrom { get; }

    decimal CalculateCourierFee(decimal orderTotal);
}
