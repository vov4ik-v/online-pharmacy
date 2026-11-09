using Pharmacy.Application.Loyalty.Policies;

namespace Pharmacy.Application.Pricing;

public class PromotionPriceDecorator(IPriceCalculator inner, IReadOnlyList<ActivePromotion> promotions)
    : PriceCalculatorDecorator(inner)
{
    public override PriceBreakdown Calculate(IReadOnlyList<PriceLine> lines)
    {
        var result = base.Calculate(lines);
        var priced = result.Lines.Select(Apply).ToList();
        return result with { Lines = priced };
    }

    private LinePrice Apply(LinePrice price)
    {
        var best = promotions
            .Where(p => p.AppliesTo(price.Line.ProductId, price.Line.CategoryId))
            .MaxBy(p => p.DiscountPercent);
        if (best is null) return price;

        var discount = Money((price.BaseTotal - price.Discount) * best.DiscountPercent / 100m);
        return price with { PromotionDiscount = price.PromotionDiscount + discount, PromotionTitle = best.Title };
    }
}
