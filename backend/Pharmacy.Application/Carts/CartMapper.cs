using Pharmacy.Application.Loyalty;
using Pharmacy.Application.Pricing;
using Pharmacy.Domain.Carts;
using Pharmacy.Domain.Catalog;

namespace Pharmacy.Application.Carts;

public static class CartMapper
{
    public static int TotalAvailable(Product product) => product.Stocks.Sum(s => Math.Max(s.Available, 0));

    public static PriceLine ToPriceLine(Product product, int quantity) =>
        new(product.Id, product.Price, quantity, product.IsSocial, product.CategoryId);

    public static IReadOnlyList<PriceLine> ToPriceLines(Cart? cart) =>
        (cart?.Items ?? [])
            .Select(i => ToPriceLine(i.Product ?? throw new InvalidOperationException("Товар позиції кошика не завантажено."), i.Quantity))
            .ToList();

    public static CartDto ToDto(Cart? cart, PriceBreakdown pricing, LoyaltyRule loyalty)
    {
        var items = (cart?.Items ?? [])
            .OrderBy(i => i.AddedAt)
            .Select(i => ToDto(i, pricing))
            .ToList();

        var loyaltyDto = new CartLoyaltyDto(
            loyalty.Category,
            loyalty.DisplayName,
            loyalty.DiscountDescription,
            loyalty.AccrualRate,
            loyalty.CalculateAccrual(pricing.Total),
            loyalty.CourierFeeFor(pricing.Total),
            loyalty.FreeDeliveryFrom);

        return new CartDto(
            items,
            items.Sum(i => i.Quantity),
            pricing.Subtotal,
            pricing.PromotionDiscount,
            pricing.LoyaltyDiscount,
            pricing.Discount,
            pricing.Total,
            items.Any(i => i.RequiresPrescription),
            loyaltyDto);
    }

    private static CartItemDto ToDto(CartItem item, PriceBreakdown pricing)
    {
        var product = item.Product ?? throw new InvalidOperationException("Товар позиції кошика не завантажено.");
        var price = pricing.For(product.Id);

        return new CartItemDto(
            product.Id,
            product.Name,
            product.ImageUrl,
            product.Manufacturer?.Name ?? string.Empty,
            product.Price,
            item.Quantity,
            product.Price * item.Quantity,
            price?.Discount ?? 0m,
            price?.PromotionTitle,
            product.RequiresPrescription,
            product.IsSocial,
            TotalAvailable(product));
    }
}
