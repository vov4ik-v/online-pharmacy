using Pharmacy.Application.Loyalty.Policies;

namespace Pharmacy.Application.Pricing;

public class BonusRedemptionDecorator(IPriceCalculator inner, IBonusPolicy policy, decimal requested, decimal balance)
    : PriceCalculatorDecorator(inner)
{
    public override PriceBreakdown Calculate(IReadOnlyList<PriceLine> lines)
    {
        var result = base.Calculate(lines);
        var available = policy.GetMaxRedeemable(result.GoodsTotal - result.BonusesRedeemed, balance);
        var redeemed = Money(Math.Min(Math.Max(requested, 0m), available));
        return result with { BonusesRedeemed = result.BonusesRedeemed + redeemed };
    }
}
