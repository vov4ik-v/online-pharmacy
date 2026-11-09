using Pharmacy.Domain.Carts;
using Pharmacy.Domain.Catalog;

namespace Pharmacy.Application.Carts;

public static class CartMapper
{
    public static CartDto Empty { get; } = new([], 0, 0m, false);

    public static int TotalAvailable(Product product) => product.Stocks.Sum(s => Math.Max(s.Available, 0));

    public static CartDto ToDto(Cart cart)
    {
        var items = cart.Items
            .OrderBy(i => i.AddedAt)
            .Select(ToDto)
            .ToList();

        return new CartDto(
            items,
            cart.TotalQuantity,
            items.Sum(i => i.LineTotal),
            items.Any(i => i.RequiresPrescription));
    }

    private static CartItemDto ToDto(CartItem item)
    {
        var product = item.Product ?? throw new InvalidOperationException("Товар позиції кошика не завантажено.");
        return new CartItemDto(
            product.Id,
            product.Name,
            product.ImageUrl,
            product.Manufacturer?.Name ?? string.Empty,
            product.Price,
            item.Quantity,
            product.Price * item.Quantity,
            product.RequiresPrescription,
            product.IsSocial,
            TotalAvailable(product));
    }
}
