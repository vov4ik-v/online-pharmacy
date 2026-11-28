using Pharmacy.Application.Loyalty;

namespace Pharmacy.Application.Pricing;

public class BonusRedemptionDecorator(IPriceCalculator inner, LoyaltyRule rule, decimal requested, decimal balance)
    : PriceCalculatorDecorator(inner)
{
    public override PriceBreakdown Calculate(IReadOnlyList<PriceLine> lines)
    {
        var result = base.Calculate(lines);
        var available = rule.GetMaxRedeemable(result.GoodsTotal - result.BonusesRedeemed, balance);
        var redeemed = Money(Math.Min(Math.Max(requested, 0m), available));
        return result with { BonusesRedeemed = result.BonusesRedeemed + redeemed };
    }
}
