using Pharmacy.Application.Carts;
using Pharmacy.Application.Common;
using Pharmacy.Application.Common.Exceptions;
using Pharmacy.Application.Pharmacies;
using Pharmacy.Domain.Carts;

namespace Pharmacy.Application.Orders;

public record RepeatOrderNoteDto(int ProductId, string ProductName, int Requested, int Added, string Reason);

public record RepeatOrderResultDto(
    CartDto Cart,
    int AddedItems,
    IReadOnlyList<RepeatOrderNoteDto> Notes,
    OrderDeliveryDto Delivery);

public interface IRepeatOrderService
{
    Task<RepeatOrderResultDto> RepeatAsync(int userId, int orderId, CancellationToken ct = default);
}

public class RepeatOrderService(
    IOrderRepository orders,
    ICartRepository carts,
    ICartService cartService,
    IPharmacyRepository pharmacies,
    IUnitOfWork unitOfWork) : IRepeatOrderService
{
    public async Task<RepeatOrderResultDto> RepeatAsync(int userId, int orderId, CancellationToken ct = default)
    {
        var original = await orders.GetForCustomerAsync(orderId, userId, ct)
            ?? throw new NotFoundException("Замовлення не знайдено.");

        var draft = original.Clone();

        var cart = await carts.GetByUserIdAsync(userId, ct);
        if (cart is null)
        {
            cart = Cart.CreateFor(userId);
            await carts.AddAsync(cart, ct);
        }

        var notes = new List<RepeatOrderNoteDto>();
        var added = 0;

        foreach (var item in draft.Items)
        {
            var product = await carts.GetProductAsync(item.ProductId, ct);
            if (product is null)
            {
                notes.Add(new(item.ProductId, item.ProductName, item.Quantity, 0, "Товар більше не продається."));
                continue;
            }

            var inCart = cart.FindItem(product.Id)?.Quantity ?? 0;
            var available = CartMapper.TotalAvailable(product) - inCart;
            var room = Cart.MaxQuantityPerItem - inCart;
            var quantity = Math.Min(item.Quantity, Math.Min(available, room));

            if (quantity <= 0)
            {
                var reason = room <= 0 ? "У кошику вже максимальна кількість." : "Зараз немає в наявності.";
                notes.Add(new(product.Id, product.Name, item.Quantity, 0, reason));
                continue;
            }

            cart.AddItem(product, quantity);
            added++;

            if (quantity < item.Quantity)
                notes.Add(new(product.Id, product.Name, item.Quantity, quantity, $"Доступно лише {quantity} шт."));
            else if (product.Price != item.UnitPrice)
                notes.Add(new(product.Id, product.Name, item.Quantity, quantity,
                    $"Ціна змінилась: було {item.UnitPrice:0.00} грн, зараз {product.Price:0.00} грн."));
        }

        await unitOfWork.SaveChangesAsync(ct);

        var pharmacy = draft.Delivery.PharmacyId is { } id ? await pharmacies.GetByIdAsync(id, ct) : null;
        var delivery = OrderMapper.ToDto(draft, pharmacy).Delivery;

        return new RepeatOrderResultDto(await cartService.GetCartAsync(userId, ct), added, notes, delivery);
    }
}
