using Pharmacy.Application.Common;
using Pharmacy.Domain.Orders;

namespace Pharmacy.Application.Orders;

public record OrderSearchFilter(
    OrderStatus? Status,
    DeliveryMethod? DeliveryMethod,
    int? PharmacyId,
    string? Search,
    int Page,
    int PageSize,
    bool PrescriptionPending = false);

public interface IOrderRepository
{
    Task AddAsync(Order order, CancellationToken ct = default);
    Task<Order?> GetByIdAsync(int orderId, CancellationToken ct = default);
    Task<Order?> GetForCustomerAsync(int orderId, int userId, CancellationToken ct = default);
    Task<IReadOnlyList<Order>> GetByCustomerAsync(int userId, CancellationToken ct = default);
    Task<PagedResult<Order>> SearchAsync(OrderSearchFilter filter, CancellationToken ct = default);
}
