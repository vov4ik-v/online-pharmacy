using Microsoft.EntityFrameworkCore;
using Pharmacy.Application.Common;
using Pharmacy.Application.Inventory;
using Pharmacy.Domain.Catalog;
using Pharmacy.Domain.Pharmacies;

namespace Pharmacy.Infrastructure.Persistence.Repositories;

public class StockRepository(PharmacyDbContext db) : IStockRepository
{
    public async Task<IReadOnlyList<Stock>> GetForProductsAsync(
        IReadOnlyCollection<int> productIds, int? pharmacyId, CancellationToken ct = default)
    {
        var query = db.Stocks.Where(s => productIds.Contains(s.ProductId));
        if (pharmacyId is { } id) query = query.Where(s => s.PharmacyId == id);
        return await query.ToListAsync(ct);
    }

    public async Task<PagedResult<Stock>> SearchAsync(PharmacyStockFilter filter, CancellationToken ct = default)
    {
        var query = db.Stocks.AsNoTracking().Where(s => s.PharmacyId == filter.PharmacyId);

        if (filter.Search is { } search)
        {
            var pattern = $"%{search}%";
            query = query.Where(s =>
                EF.Functions.ILike(s.Product!.Name, pattern) ||
                (s.Product is Medicine && EF.Functions.ILike(((Medicine)s.Product).ActiveIngredient, pattern)));
        }

        if (filter.LowOnly)
            query = query.Where(s => s.Quantity - s.Reserved <= Stock.LowStockThreshold);

        var total = await query.CountAsync(ct);
        var items = await query
            .Include(s => s.Product).ThenInclude(p => p!.Manufacturer)
            .OrderBy(s => s.Quantity - s.Reserved)
            .ThenBy(s => s.Product!.Name)
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync(ct);

        return new PagedResult<Stock>(items, filter.Page, filter.PageSize, total);
    }

    public Task<Stock?> GetAsync(int pharmacyId, int productId, CancellationToken ct = default) =>
        db.Stocks
            .Include(s => s.Product).ThenInclude(p => p!.Manufacturer)
            .Include(s => s.Pharmacy)
            .FirstOrDefaultAsync(s => s.PharmacyId == pharmacyId && s.ProductId == productId, ct);
}
