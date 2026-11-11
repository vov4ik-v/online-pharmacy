using Microsoft.EntityFrameworkCore;
using Pharmacy.Application.Admin;
using Pharmacy.Domain.Orders;
using Pharmacy.Domain.Pharmacies;
using Pharmacy.Domain.Prescriptions;
using Pharmacy.Domain.Users;

namespace Pharmacy.Infrastructure.Persistence.Queries;

public class AdminDashboardQuery(PharmacyDbContext db) : IAdminDashboardQuery
{
    private static readonly OrderStatus[] Finished = [OrderStatus.Completed, OrderStatus.Delivered];

    public async Task<AdminDashboardDto> GetAsync(DateTime dayStartUtc, DateTime monthStartUtc, DateTime nowUtc, CancellationToken ct = default)
    {
        var products = await db.Products.CountAsync(ct);
        var pharmacies = await db.Pharmacies.CountAsync(ct);
        var customers = await db.Users.CountAsync(u => u.Role == UserRole.Customer, ct);
        var pharmacists = await db.Users.CountAsync(u => u.Role == UserRole.Pharmacist, ct);
        var ordersToday = await db.Orders.CountAsync(o => o.CreatedAt >= dayStartUtc, ct);

        var revenueToday = await db.Orders
            .Where(o => Finished.Contains(o.Status) && o.UpdatedAt >= dayStartUtc)
            .SumAsync(o => (decimal?)o.Total, ct) ?? 0m;
        var revenueMonth = await db.Orders
            .Where(o => Finished.Contains(o.Status) && o.UpdatedAt >= monthStartUtc)
            .SumAsync(o => (decimal?)o.Total, ct) ?? 0m;

        var pendingPrescriptions = await db.Orders.CountAsync(o =>
            o.Prescription != null &&
            o.Prescription.Status == PrescriptionStatus.Pending &&
            o.Status != OrderStatus.Cancelled &&
            o.Status != OrderStatus.Completed, ct);

        var lowStock = await db.Stocks.CountAsync(s => s.Quantity - s.Reserved <= Stock.LowStockThreshold, ct);
        var activePromotions = await db.Promotions.CountAsync(p => p.IsEnabled && p.StartsAt <= nowUtc && p.EndsAt > nowUtc, ct);

        var byStatus = await db.Orders
            .GroupBy(o => o.Status)
            .Select(g => new StatusCountDto(g.Key, g.Count()))
            .ToListAsync(ct);

        return new AdminDashboardDto(
            products, pharmacies, customers, pharmacists, ordersToday, revenueToday, revenueMonth,
            pendingPrescriptions, lowStock, activePromotions,
            byStatus.OrderBy(s => s.Status).ToList());
    }
}
