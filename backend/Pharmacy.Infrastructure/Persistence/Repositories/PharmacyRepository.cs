using Microsoft.EntityFrameworkCore;
using Pharmacy.Application.Pharmacies;
using Pharmacy.Domain.Pharmacies;

namespace Pharmacy.Infrastructure.Persistence.Repositories;

public class PharmacyRepository(PharmacyDbContext db) : IPharmacyRepository
{
    public async Task<IReadOnlyList<PharmacyStore>> GetAllAsync(CancellationToken ct = default) =>
        await db.Pharmacies.AsNoTracking().OrderBy(p => p.Name).ToListAsync(ct);

    public async Task<IReadOnlyList<Stock>> GetAvailableStocksAsync(int productId, CancellationToken ct = default) =>
        await db.Stocks
            .AsNoTracking()
            .Include(s => s.Pharmacy)
            .Where(s => s.ProductId == productId && s.Quantity - s.Reserved > 0)
            .ToListAsync(ct);
}
