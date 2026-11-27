using Pharmacy.Application.Common;
using Pharmacy.Application.Common.Exceptions;
using Pharmacy.Application.Pharmacies;

namespace Pharmacy.Application.Orders;

public interface IAdminOrderService
{
    Task<PagedResult<AdminOrderListItemDto>> SearchAsync(OrderSearchFilter filter, CancellationToken ct = default);
    Task<OrderDto> GetAsync(int orderId, CancellationToken ct = default);
}

public class AdminOrderService(IOrderRepository orders, IPharmacyRepository pharmacies) : IAdminOrderService
{
    public async Task<PagedResult<AdminOrderListItemDto>> SearchAsync(OrderSearchFilter filter, CancellationToken ct = default)
    {
        var result = await orders.SearchAsync(filter, ct);
        var names = (await pharmacies.GetAllAsync(ct)).ToDictionary(p => p.Id, p => p.Name);
        return new PagedResult<AdminOrderListItemDto>(
            result.Items
                .Select(o => OrderMapper.ToAdminListItem(
                    o, o.Delivery.PharmacyId is { } id ? names.GetValueOrDefault(id) : null))
                .ToList(),
            result.Page, result.PageSize, result.TotalCount);
    }

    public async Task<OrderDto> GetAsync(int orderId, CancellationToken ct = default)
    {
        var order = await orders.GetByIdAsync(orderId, ct) ?? throw new NotFoundException("Замовлення не знайдено.");
        var pharmacy = order.Delivery.PharmacyId is { } id ? await pharmacies.GetByIdAsync(id, ct) : null;
        return OrderMapper.ToDto(order, pharmacy);
    }
}
