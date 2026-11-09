using Pharmacy.Domain.Loyalty;

namespace Pharmacy.Application.Loyalty;

public interface ILoyaltyRepository
{
    Task<LoyaltyCard?> GetByUserIdAsync(int userId, bool includeTransactions = false, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
}
