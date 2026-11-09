using Pharmacy.Domain.Orders;

namespace Pharmacy.Application.Orders;

public interface IOrderRepository
{
    Task AddAsync(Order order, CancellationToken ct = default);
    Task<Order?> GetForCustomerAsync(int orderId, int userId, CancellationToken ct = default);
    Task<IReadOnlyList<Order>> GetByCustomerAsync(int userId, CancellationToken ct = default);
}
