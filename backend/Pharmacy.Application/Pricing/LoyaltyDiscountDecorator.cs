using Pharmacy.Application.Loyalty;

namespace Pharmacy.Application.Pricing;

public class LoyaltyDiscountDecorator(IPriceCalculator inner, LoyaltyRule rule) : PriceCalculatorDecorator(inner)
{
    public override PriceBreakdown Calculate(IReadOnlyList<PriceLine> lines)
    {
        var result = base.Calculate(lines);
        var priced = result.Lines
            .Select(p => p with { LoyaltyDiscount = p.LoyaltyDiscount + Money(p.Total * rule.DiscountRateFor(p.Line)) })
            .ToList();
        return result with { Lines = priced };
    }
}
