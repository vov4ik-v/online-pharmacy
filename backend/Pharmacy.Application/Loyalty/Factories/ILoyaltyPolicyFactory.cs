using Pharmacy.Application.Loyalty.Policies;
using Pharmacy.Domain.Loyalty;

namespace Pharmacy.Application.Loyalty.Factories;

public interface ILoyaltyPolicyFactory
{
    CustomerCategory Category { get; }
    string DisplayName { get; }

    IDiscountPolicy CreateDiscountPolicy();
    IBonusPolicy CreateBonusPolicy();
    IDeliveryFeePolicy CreateDeliveryFeePolicy();
}
