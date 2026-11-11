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

    public async Task<IReadOnlyList<Promotion>> GetAllAsync(CancellationToken ct = default) =>
        await db.Promotions.AsNoTracking().OrderByDescending(p => p.StartsAt).ToListAsync(ct);

    public Task<Promotion?> GetAsync(int id, CancellationToken ct = default) =>
        db.Promotions.FirstOrDefaultAsync(p => p.Id == id, ct);

    public async Task AddAsync(Promotion promotion, CancellationToken ct = default) => await db.Promotions.AddAsync(promotion, ct);

    public void Remove(Promotion promotion) => db.Promotions.Remove(promotion);
}
