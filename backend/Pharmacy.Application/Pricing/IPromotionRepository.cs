using Pharmacy.Domain.Promotions;

namespace Pharmacy.Application.Pricing;

public interface IPromotionRepository
{
    Task<IReadOnlyList<Promotion>> GetActiveAsync(DateTime moment, CancellationToken ct = default);
}
