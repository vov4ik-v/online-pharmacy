using Pharmacy.Application.Loyalty.Policies;

namespace Pharmacy.Application.Pricing;

public class LoyaltyDiscountDecorator(IPriceCalculator inner, IDiscountPolicy policy) : PriceCalculatorDecorator(inner)
{
    public override PriceBreakdown Calculate(IReadOnlyList<PriceLine> lines)
    {
        var result = base.Calculate(lines);
        var priced = result.Lines
            .Select(p => p with { LoyaltyDiscount = p.LoyaltyDiscount + Money(p.Total * policy.GetDiscountRate(p.Line)) })
            .ToList();
        return result with { Lines = priced };
    }
}
