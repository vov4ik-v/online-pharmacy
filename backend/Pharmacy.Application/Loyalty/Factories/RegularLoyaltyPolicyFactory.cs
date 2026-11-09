using Pharmacy.Application.Loyalty.Policies;
using Pharmacy.Domain.Loyalty;

namespace Pharmacy.Application.Loyalty.Factories;

public class RegularLoyaltyPolicyFactory : ILoyaltyPolicyFactory
{
    public CustomerCategory Category => CustomerCategory.Regular;
    public string DisplayName => "Звичайний";

    public IDiscountPolicy CreateDiscountPolicy() => new NoDiscountPolicy();

    public IBonusPolicy CreateBonusPolicy() => new PercentBonusPolicy(accrualRate: 0.03m, maxRedeemShare: 0.30m);

    public IDeliveryFeePolicy CreateDeliveryFeePolicy() => new ThresholdDeliveryFeePolicy(baseFee: 70m, freeFrom: 1000m);
}
