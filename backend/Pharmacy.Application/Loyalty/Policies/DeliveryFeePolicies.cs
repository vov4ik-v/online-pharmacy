namespace Pharmacy.Application.Loyalty.Policies;

public class ThresholdDeliveryFeePolicy(decimal baseFee, decimal freeFrom) : IDeliveryFeePolicy
{
    public decimal BaseFee => baseFee;
    public decimal? FreeDeliveryFrom => freeFrom;

    public decimal CalculateCourierFee(decimal orderTotal) => orderTotal >= freeFrom ? 0m : baseFee;
}

public class FreeDeliveryFeePolicy : IDeliveryFeePolicy
{
    public decimal BaseFee => 0m;
    public decimal? FreeDeliveryFrom => 0m;

    public decimal CalculateCourierFee(decimal orderTotal) => 0m;
}
