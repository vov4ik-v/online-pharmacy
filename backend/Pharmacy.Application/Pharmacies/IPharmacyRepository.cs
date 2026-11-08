using Pharmacy.Domain.Pharmacies;

namespace Pharmacy.Application.Pharmacies;

public interface IPharmacyRepository
{
    Task<PharmacyStore?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<PharmacyStore>> GetAllAsync(CancellationToken ct = default);
    Task<IReadOnlyList<Stock>> GetAvailableStocksAsync(int productId, CancellationToken ct = default);
}
