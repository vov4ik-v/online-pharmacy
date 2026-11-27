using Microsoft.EntityFrameworkCore;
using Pharmacy.Application.Common;
using Pharmacy.Application.Orders;
using Pharmacy.Domain.Orders;
using Pharmacy.Domain.Prescriptions;

namespace Pharmacy.Infrastructure.Persistence.Repositories;

public class OrderRepository(PharmacyDbContext db) : IOrderRepository
{
    public async Task AddAsync(Order order, CancellationToken ct = default) =>
        await db.Orders.AddAsync(order, ct);

    public Task<Order?> GetByIdAsync(int orderId, CancellationToken ct = default) =>
        Detailed().FirstOrDefaultAsync(o => o.Id == orderId, ct);

    public Task<Order?> GetForCustomerAsync(int orderId, int userId, CancellationToken ct = default) =>
        Detailed().FirstOrDefaultAsync(o => o.Id == orderId && o.UserId == userId, ct);

    public async Task<IReadOnlyList<Order>> GetByCustomerAsync(int userId, CancellationToken ct = default) =>
        await db.Orders
            .AsNoTracking()
            .Include(o => o.Items)
            .Where(o => o.UserId == userId)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync(ct);

    public async Task<PagedResult<Order>> SearchAsync(OrderSearchFilter filter, CancellationToken ct = default)
    {
        var query = db.Orders.AsNoTracking();

        if (filter.Status is { } status) query = query.Where(o => o.Status == status);
        if (filter.DeliveryMethod is { } method) query = query.Where(o => o.Delivery.Method == method);
        if (filter.PharmacyId is { } pharmacyId) query = query.Where(o => o.Delivery.PharmacyId == pharmacyId);
        if (filter.PrescriptionPending)
            query = query.Where(o =>
                o.Prescription != null &&
                o.Prescription.Status == PrescriptionStatus.Pending &&
                o.Status != OrderStatus.Cancelled &&
                o.Status != OrderStatus.Completed &&
                o.Status != OrderStatus.Delivered);
        if (filter.Search is { } search)
        {
            var pattern = $"%{search}%";
            query = query.Where(o =>
                EF.Functions.ILike(o.Number, pattern) ||
                EF.Functions.ILike(o.User!.FullName, pattern) ||
                EF.Functions.ILike(o.Delivery.RecipientPhone, pattern));
        }

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(o => o.CreatedAt)
            .Include(o => o.Items)
            .Include(o => o.User)
            .Include(o => o.Prescription)
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .AsSplitQuery()
            .ToListAsync(ct);

        return new PagedResult<Order>(items, filter.Page, filter.PageSize, total);
    }

    private IQueryable<Order> Detailed() =>
        db.Orders
            .Include(o => o.Items)
            .Include(o => o.Payment)
            .Include(o => o.Prescription)
            .Include(o => o.History)
            .Include(o => o.User)
            .AsSplitQuery();
}
