using Microsoft.EntityFrameworkCore;
using Pharmacy.Application.Orders;
using Pharmacy.Domain.Orders;

namespace Pharmacy.Infrastructure.Persistence.Repositories;

public class OrderRepository(PharmacyDbContext db) : IOrderRepository
{
    public async Task AddAsync(Order order, CancellationToken ct = default) =>
        await db.Orders.AddAsync(order, ct);

    public Task<Order?> GetForCustomerAsync(int orderId, int userId, CancellationToken ct = default) =>
        db.Orders
            .Include(o => o.Items)
            .Include(o => o.Payment)
            .Include(o => o.Prescription)
            .AsSplitQuery()
            .FirstOrDefaultAsync(o => o.Id == orderId && o.UserId == userId, ct);

    public async Task<IReadOnlyList<Order>> GetByCustomerAsync(int userId, CancellationToken ct = default) =>
        await db.Orders
            .AsNoTracking()
            .Include(o => o.Items)
            .Where(o => o.UserId == userId)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync(ct);
}
