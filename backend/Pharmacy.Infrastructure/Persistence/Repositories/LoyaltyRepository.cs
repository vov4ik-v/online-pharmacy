using Microsoft.EntityFrameworkCore;
using Pharmacy.Application.Loyalty;
using Pharmacy.Domain.Loyalty;

namespace Pharmacy.Infrastructure.Persistence.Repositories;

public class LoyaltyRepository(PharmacyDbContext db) : ILoyaltyRepository
{
    public Task<LoyaltyCard?> GetByUserIdAsync(int userId, int recentTransactions = 0, CancellationToken ct = default)
    {
        IQueryable<LoyaltyCard> query = db.LoyaltyCards;
        if (recentTransactions > 0)
            query = query.Include(c => c.Transactions
                .OrderByDescending(t => t.CreatedAt)
                .ThenByDescending(t => t.Id)
                .Take(recentTransactions));
        return query.FirstOrDefaultAsync(c => c.UserId == userId, ct);
    }

    public Task<bool> HasAccrualForOrderAsync(int orderId, CancellationToken ct = default) =>
        db.BonusTransactions.AnyAsync(t => t.OrderId == orderId && t.Type == BonusTransactionType.Accrual, ct);

    public Task SaveChangesAsync(CancellationToken ct = default) => db.SaveChangesAsync(ct);
}
