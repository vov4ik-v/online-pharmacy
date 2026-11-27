using Pharmacy.Domain.Pharmacies;

namespace Pharmacy.Application.Admin.Network;

public interface IAdminNetworkRepository
{
    Task<IReadOnlyList<AdminPharmacyDto>> GetPharmaciesAsync(CancellationToken ct = default);
    Task<PharmacyStore?> GetPharmacyAsync(int id, CancellationToken ct = default);
    Task AddPharmacyAsync(PharmacyStore pharmacy, CancellationToken ct = default);
    void RemovePharmacy(PharmacyStore pharmacy);
    Task<bool> PharmacyInUseAsync(int id, CancellationToken ct = default);

    Task<Stock?> GetStockAsync(int pharmacyId, int productId, CancellationToken ct = default);
    Task<bool> ProductExistsAsync(int productId, CancellationToken ct = default);
    Task AddStockAsync(Stock stock, CancellationToken ct = default);
}
