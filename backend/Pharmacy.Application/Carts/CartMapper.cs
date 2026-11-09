using Pharmacy.Application.Loyalty.Factories;
using Pharmacy.Application.Loyalty.Policies;
using Pharmacy.Domain.Carts;
using Pharmacy.Domain.Catalog;

namespace Pharmacy.Application.Carts;

public static class CartMapper
{
    public static int TotalAvailable(Product product) => product.Stocks.Sum(s => Math.Max(s.Available, 0));

    public static CartDto ToDto(Cart? cart, ILoyaltyPolicyFactory loyalty)
    {
        var discountPolicy = loyalty.CreateDiscountPolicy();
        var bonusPolicy = loyalty.CreateBonusPolicy();
        var deliveryPolicy = loyalty.CreateDeliveryFeePolicy();

        var items = (cart?.Items ?? [])
            .OrderBy(i => i.AddedAt)
            .Select(i => ToDto(i, discountPolicy))
            .ToList();

        var subtotal = items.Sum(i => i.LineTotal);
        var discount = items.Sum(i => i.Discount);
        var total = subtotal - discount;

        var loyaltyDto = new CartLoyaltyDto(
            loyalty.Category,
            loyalty.DisplayName,
            discountPolicy.Description,
            bonusPolicy.AccrualRate,
            bonusPolicy.CalculateAccrual(total),
            deliveryPolicy.CalculateCourierFee(total),
            deliveryPolicy.FreeDeliveryFrom);

        return new CartDto(
            items,
            items.Sum(i => i.Quantity),
            subtotal,
            discount,
            total,
            items.Any(i => i.RequiresPrescription),
            loyaltyDto);
    }

    private static CartItemDto ToDto(CartItem item, IDiscountPolicy discountPolicy)
    {
        var product = item.Product ?? throw new InvalidOperationException("Товар позиції кошика не завантажено.");
        var line = new PriceLine(product.Id, product.Price, item.Quantity, product.IsSocial);

        return new CartItemDto(
            product.Id,
            product.Name,
            product.ImageUrl,
            product.Manufacturer?.Name ?? string.Empty,
            product.Price,
            item.Quantity,
            line.Total,
            discountPolicy.CalculateDiscount(line),
            product.RequiresPrescription,
            product.IsSocial,
            TotalAvailable(product));
    }
}
