using Pharmacy.Application.Common;
using Pharmacy.Application.Common.Exceptions;
using Pharmacy.Application.Pharmacies;

namespace Pharmacy.Application.Orders;

public interface IStaffOrderService
{
    Task<PagedResult<StaffOrderListItemDto>> SearchAsync(StaffActor actor, StaffOrderFilter filter, CancellationToken ct = default);
    Task<OrderDto> GetAsync(StaffActor actor, int orderId, CancellationToken ct = default);
}

public class StaffOrderService(IOrderRepository orders, IPharmacyRepository pharmacies) : IStaffOrderService
{
    public async Task<PagedResult<StaffOrderListItemDto>> SearchAsync(StaffActor actor, StaffOrderFilter filter, CancellationToken ct = default)
    {
        var result = await orders.SearchAsync(OrderAccessPolicy.Restrict(actor, filter), ct);
        var names = (await pharmacies.GetAllAsync(ct)).ToDictionary(p => p.Id, p => p.Name);
        return new PagedResult<StaffOrderListItemDto>(
            result.Items
                .Select(o => OrderMapper.ToStaffListItem(
                    o, o.Delivery.PharmacyId is { } id ? names.GetValueOrDefault(id) : null))
                .ToList(),
            result.Page, result.PageSize, result.TotalCount);
    }

    public async Task<OrderDto> GetAsync(StaffActor actor, int orderId, CancellationToken ct = default)
    {
        var order = await orders.GetByIdAsync(orderId, ct) ?? throw new NotFoundException("Замовлення не знайдено.");
        OrderAccessPolicy.EnsureCanManage(actor, order);
        var pharmacy = order.Delivery.PharmacyId is { } id ? await pharmacies.GetByIdAsync(id, ct) : null;
        return OrderMapper.ToDto(order, pharmacy);
    }
}
