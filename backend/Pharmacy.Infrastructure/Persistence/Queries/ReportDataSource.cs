using Microsoft.EntityFrameworkCore;
using Pharmacy.Application.Reports;
using Pharmacy.Domain.Loyalty;
using Pharmacy.Domain.Orders;

namespace Pharmacy.Infrastructure.Persistence.Queries;

public class ReportDataSource(PharmacyDbContext db) : IReportDataSource
{
    public async Task<IReadOnlyList<DailySalesRow>> GetDailySalesAsync(DateTime fromUtc, DateTime toUtc, CancellationToken ct = default)
    {
        var orders = await db.Orders
            .AsNoTracking()
            .Where(o => o.Status != OrderStatus.Cancelled && o.CreatedAt >= fromUtc && o.CreatedAt < toUtc)
            .Select(o => new
            {
                o.CreatedAt,
                o.Subtotal,
                o.Discount,
                o.BonusesRedeemed,
                o.Total,
                Items = o.Items.Sum(i => i.Quantity)
            })
            .ToListAsync(ct);

        return orders
            .GroupBy(o => DateOnly.FromDateTime(o.CreatedAt))
            .Select(g => new DailySalesRow(
                g.Key, g.Count(), g.Sum(o => o.Items), g.Sum(o => o.Subtotal), g.Sum(o => o.Discount),
                g.Sum(o => o.BonusesRedeemed), g.Sum(o => o.Total)))
            .ToList();
    }

    public async Task<IReadOnlyList<ProductSalesRow>> GetProductSalesAsync(DateTime fromUtc, DateTime toUtc, CancellationToken ct = default)
    {
        var lines = await (
                from item in db.OrderItems.AsNoTracking()
                join order in db.Orders on item.OrderId equals order.Id
                join product in db.Products on item.ProductId equals product.Id
                where order.Status != OrderStatus.Cancelled && order.CreatedAt >= fromUtc && order.CreatedAt < toUtc
                select new
                {
                    item.ProductId,
                    item.ProductName,
                    CategoryName = product.Category!.Name,
                    item.Quantity,
                    Revenue = item.UnitPrice * item.Quantity - item.Discount
                })
            .ToListAsync(ct);

        return lines
            .GroupBy(l => l.ProductId)
            .Select(g => new ProductSalesRow(
                g.Key, g.First().ProductName, g.First().CategoryName, g.Sum(l => l.Quantity),
                Math.Round(g.Sum(l => l.Revenue), 2, MidpointRounding.AwayFromZero)))
            .ToList();
    }

    public async Task<IReadOnlyList<LowStockRow>> GetLowStockAsync(int threshold, CancellationToken ct = default) =>
        await db.Stocks
            .AsNoTracking()
            .Where(s => s.Quantity - s.Reserved <= threshold)
            .Select(s => new LowStockRow(s.Pharmacy!.Name, s.Product!.Name, s.Quantity, s.Reserved, s.Quantity - s.Reserved))
            .ToListAsync(ct);

    public async Task<IReadOnlyList<LoyaltyCategoryRow>> GetLoyaltyAsync(DateTime fromUtc, DateTime toUtc, CancellationToken ct = default)
    {
        var customers = await db.LoyaltyCards
            .AsNoTracking()
            .GroupBy(c => c.Category)
            .Select(g => new { Category = g.Key, Count = g.Count() })
            .ToListAsync(ct);

        var orders = await (
                from order in db.Orders.AsNoTracking()
                join card in db.LoyaltyCards on order.UserId equals card.UserId
                where order.Status != OrderStatus.Cancelled && order.CreatedAt >= fromUtc && order.CreatedAt < toUtc
                group order by card.Category into g
                select new { Category = g.Key, Count = g.Count(), Revenue = g.Sum(o => o.Total) })
            .ToListAsync(ct);

        var bonuses = await (
                from tx in db.BonusTransactions.AsNoTracking()
                join card in db.LoyaltyCards on tx.LoyaltyCardId equals card.Id
                where tx.CreatedAt >= fromUtc && tx.CreatedAt < toUtc
                group tx by new { card.Category, tx.Type } into g
                select new { g.Key.Category, g.Key.Type, Amount = g.Sum(t => t.Amount) })
            .ToListAsync(ct);

        return Enum.GetValues<CustomerCategory>()
            .Select(category => new LoyaltyCategoryRow(
                category,
                customers.FirstOrDefault(c => c.Category == category)?.Count ?? 0,
                orders.FirstOrDefault(o => o.Category == category)?.Count ?? 0,
                orders.FirstOrDefault(o => o.Category == category)?.Revenue ?? 0m,
                bonuses.Where(b => b.Category == category && b.Type == BonusTransactionType.Accrual).Sum(b => b.Amount),
                -bonuses.Where(b => b.Category == category && b.Type == BonusTransactionType.Redemption).Sum(b => b.Amount)))
            .ToList();
    }
}
