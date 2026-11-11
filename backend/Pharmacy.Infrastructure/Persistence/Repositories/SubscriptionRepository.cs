using Microsoft.EntityFrameworkCore;
using Pharmacy.Application.Subscriptions;
using Pharmacy.Domain.Notifications;

namespace Pharmacy.Infrastructure.Persistence.Repositories;

public class SubscriptionRepository(PharmacyDbContext db) : ISubscriptionRepository
{
    public async Task AddAsync(AvailabilitySubscription subscription, CancellationToken ct = default) =>
        await db.AvailabilitySubscriptions.AddAsync(subscription, ct);

    public Task<AvailabilitySubscription?> FindActiveAsync(int userId, int productId, int? pharmacyId, CancellationToken ct = default) =>
        db.AvailabilitySubscriptions.FirstOrDefaultAsync(s =>
            s.UserId == userId && s.ProductId == productId && s.PharmacyId == pharmacyId && s.NotifiedAt == null, ct);

    public Task<AvailabilitySubscription?> GetAsync(int userId, int id, CancellationToken ct = default) =>
        db.AvailabilitySubscriptions.FirstOrDefaultAsync(s => s.UserId == userId && s.Id == id, ct);

    public async Task<IReadOnlyList<SubscriptionView>> GetActiveForUserAsync(int userId, CancellationToken ct = default)
    {
        var rows = await (
                from s in db.AvailabilitySubscriptions.AsNoTracking()
                join p in db.Products on s.ProductId equals p.Id
                join ph in db.Pharmacies on s.PharmacyId equals ph.Id into phs
                from ph in phs.DefaultIfEmpty()
                where s.UserId == userId && s.NotifiedAt == null
                orderby s.CreatedAt descending
                select new { s, ProductName = p.Name, PharmacyName = ph == null ? null : ph.Name })
            .ToListAsync(ct);
        return rows.Select(r => new SubscriptionView(r.s, r.ProductName, r.PharmacyName)).ToList();
    }

    public async Task<IReadOnlyList<AvailabilitySubscription>> GetActiveForProductAsync(int productId, CancellationToken ct = default) =>
        await db.AvailabilitySubscriptions.Where(s => s.ProductId == productId && s.NotifiedAt == null).ToListAsync(ct);

    public void Remove(AvailabilitySubscription subscription) => db.AvailabilitySubscriptions.Remove(subscription);
}
