using Pharmacy.Application.Loyalty.Policies;

namespace Pharmacy.Application.Pricing;

public record LinePrice(PriceLine Line, decimal PromotionDiscount = 0m, string? PromotionTitle = null, decimal LoyaltyDiscount = 0m)
{
    public decimal BaseTotal => Line.Total;
    public decimal Discount => PromotionDiscount + LoyaltyDiscount;
    public decimal Total => BaseTotal - Discount;
}

public record PriceBreakdown(IReadOnlyList<LinePrice> Lines, decimal BonusesRedeemed = 0m)
{
    public decimal Subtotal => Lines.Sum(l => l.BaseTotal);
    public decimal PromotionDiscount => Lines.Sum(l => l.PromotionDiscount);
    public decimal LoyaltyDiscount => Lines.Sum(l => l.LoyaltyDiscount);
    public decimal Discount => PromotionDiscount + LoyaltyDiscount;
    public decimal GoodsTotal => Subtotal - Discount;
    public decimal Total => GoodsTotal - BonusesRedeemed;

    public LinePrice? For(int productId) => Lines.FirstOrDefault(l => l.Line.ProductId == productId);
}
