using Pharmacy.Application.Common.Exceptions;
using Pharmacy.Domain.Orders;
using Pharmacy.Domain.Pharmacies;

namespace Pharmacy.Application.Inventory;

public interface IInventoryService
{
    Task ReserveForPickupAsync(Order order, CancellationToken ct = default);
    Task ApplyTransitionAsync(Order order, OrderStatus from, CancellationToken ct = default);
}

public class InventoryService(IStockRepository stocks) : IInventoryService
{
    private static readonly OrderStatus[] HoldingStatuses = [OrderStatus.New, OrderStatus.Confirmed, OrderStatus.ReadyForPickup];

    public async Task ReserveForPickupAsync(Order order, CancellationToken ct = default)
    {
        if (order.Delivery.Method != DeliveryMethod.Pickup) return;

        var byProduct = await LoadAsync(order, order.Delivery.PharmacyId, ct);
        foreach (var item in order.Items)
        {
            var stock = byProduct[item.ProductId].FirstOrDefault();
            if (stock is null || !stock.IsAvailable(item.Quantity))
                throw new BusinessRuleException($"«{item.ProductName}» вже недостатньо в обраній аптеці.");
            stock.Reserve(item.Quantity);
        }
    }

    public async Task ApplyTransitionAsync(Order order, OrderStatus from, CancellationToken ct = default)
    {
        var to = order.Status;
        var pickup = order.Delivery.Method == DeliveryMethod.Pickup;

        if (pickup && to == OrderStatus.Cancelled && HoldingStatuses.Contains(from))
            await ForEachPickupStockAsync(order, (stock, qty) => stock.ReleaseReservation(qty), ct);
        else if (pickup && to == OrderStatus.Completed)
            await ForEachPickupStockAsync(order, (stock, qty) => stock.ConsumeReserved(qty), ct);
        else if (!pickup && to == OrderStatus.Shipped)
            await WriteOffForCourierAsync(order, ct);
    }

    private async Task ForEachPickupStockAsync(Order order, Action<Stock, int> action, CancellationToken ct)
    {
        var byProduct = await LoadAsync(order, order.Delivery.PharmacyId, ct);
        foreach (var item in order.Items)
        {
            var stock = byProduct[item.ProductId].FirstOrDefault()
                ?? throw new InvalidOperationException($"Немає запису залишку для товару {item.ProductId}.");
            action(stock, item.Quantity);
        }
    }

    private async Task WriteOffForCourierAsync(Order order, CancellationToken ct)
    {
        var byProduct = await LoadAsync(order, null, ct);
        foreach (var item in order.Items)
        {
            var left = item.Quantity;
            foreach (var stock in byProduct[item.ProductId].OrderByDescending(s => s.Available))
            {
                if (left == 0) break;
                var take = Math.Min(left, Math.Max(stock.Available, 0));
                if (take == 0) continue;
                stock.WriteOff(take);
                left -= take;
            }
            if (left > 0)
                throw new BusinessRuleException($"Недостатньо «{item.ProductName}» на складах, щоб передати замовлення кур'єру.");
        }
    }

    private async Task<ILookup<int, Stock>> LoadAsync(Order order, int? pharmacyId, CancellationToken ct)
    {
        var productIds = order.Items.Select(i => i.ProductId).Distinct().ToList();
        return (await stocks.GetForProductsAsync(productIds, pharmacyId, ct)).ToLookup(s => s.ProductId);
    }
}
