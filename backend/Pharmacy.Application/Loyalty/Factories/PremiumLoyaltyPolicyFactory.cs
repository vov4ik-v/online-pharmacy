using Pharmacy.Application.Loyalty.Policies;
using Pharmacy.Domain.Loyalty;

namespace Pharmacy.Application.Loyalty.Factories;

public class PremiumLoyaltyPolicyFactory : ILoyaltyPolicyFactory
{
    public CustomerCategory Category => CustomerCategory.Premium;
    public string DisplayName => "Преміум";

    public IDiscountPolicy CreateDiscountPolicy() => new AllProductsDiscountPolicy(rate: 0.05m);

    public IBonusPolicy CreateBonusPolicy() => new PercentBonusPolicy(accrualRate: 0.07m, maxRedeemShare: 0.50m);

    public IDeliveryFeePolicy CreateDeliveryFeePolicy() => new FreeDeliveryFeePolicy();
}
