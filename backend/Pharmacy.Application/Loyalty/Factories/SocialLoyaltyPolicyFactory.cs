using Pharmacy.Application.Loyalty.Policies;
using Pharmacy.Domain.Loyalty;

namespace Pharmacy.Application.Loyalty.Factories;

public class SocialLoyaltyPolicyFactory : ILoyaltyPolicyFactory
{
    public CustomerCategory Category => CustomerCategory.Social;
    public string DisplayName => "Соціальний";

    public IDiscountPolicy CreateDiscountPolicy() => new SocialProductsDiscountPolicy(rate: 0.20m);

    public IBonusPolicy CreateBonusPolicy() => new PercentBonusPolicy(accrualRate: 0.03m, maxRedeemShare: 0.50m);

    public IDeliveryFeePolicy CreateDeliveryFeePolicy() => new ThresholdDeliveryFeePolicy(baseFee: 40m, freeFrom: 500m);
}
