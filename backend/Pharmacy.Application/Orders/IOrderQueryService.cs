using Pharmacy.Application.Common.Exceptions;
using Pharmacy.Application.Pharmacies;

namespace Pharmacy.Application.Orders;

public interface IOrderQueryService
{
    Task<IReadOnlyList<OrderListItemDto>> GetMyOrdersAsync(int userId, CancellationToken ct = default);
    Task<OrderDto> GetMyOrderAsync(int userId, int orderId, CancellationToken ct = default);
}

public class OrderQueryService(IOrderRepository orders, IPharmacyRepository pharmacies) : IOrderQueryService
{
    public async Task<IReadOnlyList<OrderListItemDto>> GetMyOrdersAsync(int userId, CancellationToken ct = default) =>
        (await orders.GetByCustomerAsync(userId, ct)).Select(OrderMapper.ToListItem).ToList();

    public async Task<OrderDto> GetMyOrderAsync(int userId, int orderId, CancellationToken ct = default)
    {
        var order = await orders.GetForCustomerAsync(orderId, userId, ct)
            ?? throw new NotFoundException("Замовлення не знайдено.");
        var pharmacy = order.Delivery.PharmacyId is { } id ? await pharmacies.GetByIdAsync(id, ct) : null;
        return OrderMapper.ToDto(order, pharmacy);
    }
}
