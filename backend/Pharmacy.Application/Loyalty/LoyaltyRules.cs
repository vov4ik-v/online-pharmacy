using Pharmacy.Application.Pricing;
using Pharmacy.Domain.Loyalty;

namespace Pharmacy.Application.Loyalty;

public record LoyaltyRule(
    CustomerCategory Category,
    string DisplayName,
    decimal DiscountRate,
    bool DiscountOnSocialOnly,
    decimal AccrualRate,
    decimal MaxRedeemShare,
    decimal CourierFee,
    decimal? FreeDeliveryFrom)
{
    public string DiscountDescription =>
        DiscountRate == 0m ? "Без знижки, лише бонуси"
        : DiscountOnSocialOnly ? $"Знижка {DiscountRate * 100:0}% на соціальні препарати"
        : $"Знижка {DiscountRate * 100:0}% на всі товари";

    public decimal DiscountRateFor(PriceLine line) => DiscountOnSocialOnly && !line.IsSocial ? 0m : DiscountRate;

    public decimal CalculateAccrual(decimal paidAmount) =>
        paidAmount <= 0 ? 0m : Math.Round(paidAmount * AccrualRate, 2, MidpointRounding.ToZero);

    public decimal GetMaxRedeemable(decimal orderTotal, decimal balance) =>
        orderTotal <= 0
            ? 0m
            : Math.Min(Math.Max(balance, 0m), Math.Round(orderTotal * MaxRedeemShare, 2, MidpointRounding.ToZero));

    public decimal CourierFeeFor(decimal goodsTotal) =>
        FreeDeliveryFrom is { } freeFrom && goodsTotal >= freeFrom ? 0m : CourierFee;
}

public static class LoyaltyRules
{
    public static readonly IReadOnlyList<LoyaltyRule> All =
    [
        new(CustomerCategory.Regular, "Звичайний", 0m, false, 0.03m, 0.30m, 70m, 1000m),
        new(CustomerCategory.Social, "Соціальний", 0.20m, true, 0.03m, 0.50m, 40m, 500m),
        new(CustomerCategory.Premium, "Преміум", 0.05m, false, 0.07m, 0.50m, 0m, 0m)
    ];

    public static LoyaltyRule For(CustomerCategory category) => All.First(r => r.Category == category);
}
