using Microsoft.EntityFrameworkCore;
using Pharmacy.Application.Loyalty;
using Pharmacy.Domain.Loyalty;

namespace Pharmacy.Infrastructure.Persistence.Repositories;

public class LoyaltyRepository(PharmacyDbContext db) : ILoyaltyRepository
{
    public Task<LoyaltyCard?> GetByUserIdAsync(int userId, bool includeTransactions = false, CancellationToken ct = default)
    {
        IQueryable<LoyaltyCard> query = db.LoyaltyCards;
        if (includeTransactions) query = query.Include(c => c.Transactions);
        return query.FirstOrDefaultAsync(c => c.UserId == userId, ct);
    }

    public Task SaveChangesAsync(CancellationToken ct = default) => db.SaveChangesAsync(ct);
}
