using Microsoft.EntityFrameworkCore;
using Pharmacy.Application.Inventory;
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
}
