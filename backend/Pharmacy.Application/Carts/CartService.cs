using Pharmacy.Application.Common.Exceptions;
using Pharmacy.Application.Loyalty;
using Pharmacy.Application.Loyalty.Factories;
using Pharmacy.Application.Pricing;
using Pharmacy.Domain.Carts;
using Pharmacy.Domain.Catalog;
using Pharmacy.Domain.Loyalty;

namespace Pharmacy.Application.Carts;

public class CartService(
    ICartRepository carts,
    ILoyaltyRepository loyaltyCards,
    ILoyaltyPolicyFactoryProvider loyaltyFactories,
    IPricingService pricing) : ICartService
{
    public async Task<CartDto> GetCartAsync(int userId, CancellationToken ct = default)
    {
        var cart = await carts.GetByUserIdAsync(userId, ct);
        return await ToDtoAsync(userId, cart, ct);
    }

    public async Task<CartDto> AddItemAsync(int userId, int productId, int quantity, CancellationToken ct = default)
    {
        var product = await carts.GetProductAsync(productId, ct)
            ?? throw new NotFoundException($"Товар з id {productId} не знайдено.");

        var cart = await carts.GetByUserIdAsync(userId, ct);
        if (cart is null)
        {
            cart = Cart.CreateFor(userId);
            await carts.AddAsync(cart, ct);
        }

        var alreadyInCart = cart.FindItem(productId)?.Quantity ?? 0;
        EnsureAvailable(product, alreadyInCart + quantity);

        cart.AddItem(product, quantity);
        await carts.SaveChangesAsync(ct);
        return await ToDtoAsync(userId, cart, ct);
    }

    public async Task<CartDto> ChangeQuantityAsync(int userId, int productId, int quantity, CancellationToken ct = default)
    {
        var cart = await GetExistingCartAsync(userId, ct);
        var item = cart.FindItem(productId) ?? throw new NotFoundException("Цього товару немає в кошику.");

        if (quantity > item.Quantity) EnsureAvailable(item.Product!, quantity);

        cart.ChangeQuantity(productId, quantity);
        await carts.SaveChangesAsync(ct);
        return await ToDtoAsync(userId, cart, ct);
    }

    public async Task<CartDto> RemoveItemAsync(int userId, int productId, CancellationToken ct = default)
    {
        var cart = await GetExistingCartAsync(userId, ct);
        if (cart.FindItem(productId) is null) throw new NotFoundException("Цього товару немає в кошику.");

        cart.RemoveItem(productId);
        await carts.SaveChangesAsync(ct);
        return await ToDtoAsync(userId, cart, ct);
    }

    public async Task<CartDto> ClearAsync(int userId, CancellationToken ct = default)
    {
        var cart = await carts.GetByUserIdAsync(userId, ct);
        if (cart is null) return await ToDtoAsync(userId, null, ct);

        cart.Clear();
        await carts.SaveChangesAsync(ct);
        return await ToDtoAsync(userId, cart, ct);
    }

    private async Task<CartDto> ToDtoAsync(int userId, Cart? cart, CancellationToken ct)
    {
        var card = await loyaltyCards.GetByUserIdAsync(userId, ct: ct);
        var category = card?.Category ?? CustomerCategory.Regular;
        var breakdown = await pricing.CalculateAsync(new PricingRequest(CartMapper.ToPriceLines(cart), category), ct);
        return CartMapper.ToDto(cart, breakdown, loyaltyFactories.GetFactory(category));
    }

    private async Task<Cart> GetExistingCartAsync(int userId, CancellationToken ct) =>
        await carts.GetByUserIdAsync(userId, ct) ?? throw new NotFoundException("Кошик порожній.");

    private static void EnsureAvailable(Product product, int quantity)
    {
        var available = CartMapper.TotalAvailable(product);
        if (available == 0)
            throw new BusinessRuleException($"Товару «{product.Name}» зараз немає в жодній аптеці.");
        if (quantity > available)
            throw new BusinessRuleException($"Товару «{product.Name}» доступно лише {available} шт.");
    }
}
