using Pharmacy.Domain.Loyalty;

namespace Pharmacy.Application.Loyalty;

public interface ILoyaltyRepository
{
    Task<LoyaltyCard?> GetByUserIdAsync(int userId, int recentTransactions = 0, CancellationToken ct = default);
    Task<bool> HasAccrualForOrderAsync(int orderId, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
}
