using Microsoft.EntityFrameworkCore;
using Pharmacy.Application.Pricing;
using Pharmacy.Domain.Promotions;

namespace Pharmacy.Infrastructure.Persistence.Repositories;

public class PromotionRepository(PharmacyDbContext db) : IPromotionRepository
{
    public async Task<IReadOnlyList<Promotion>> GetActiveAsync(DateTime moment, CancellationToken ct = default) =>
        await db.Promotions
            .AsNoTracking()
            .Where(p => p.IsEnabled && p.StartsAt <= moment && p.EndsAt > moment)
            .OrderBy(p => p.EndsAt)
            .ToListAsync(ct);
}
