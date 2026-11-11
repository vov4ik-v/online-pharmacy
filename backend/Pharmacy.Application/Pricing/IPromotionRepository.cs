using Pharmacy.Domain.Promotions;

namespace Pharmacy.Application.Pricing;

public interface IPromotionRepository
{
    Task<IReadOnlyList<Promotion>> GetActiveAsync(DateTime moment, CancellationToken ct = default);
    Task<IReadOnlyList<Promotion>> GetAllAsync(CancellationToken ct = default);
    Task<Promotion?> GetAsync(int id, CancellationToken ct = default);
    Task AddAsync(Promotion promotion, CancellationToken ct = default);
    void Remove(Promotion promotion);
}
