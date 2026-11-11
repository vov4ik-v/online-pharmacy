using Pharmacy.Domain.Pharmacies;
using Pharmacy.Domain.Users;

namespace Pharmacy.Application.Admin.Network;

public interface IAdminNetworkRepository
{
    Task<IReadOnlyList<AdminPharmacyDto>> GetPharmaciesAsync(CancellationToken ct = default);
    Task<PharmacyStore?> GetPharmacyAsync(int id, CancellationToken ct = default);
    Task AddPharmacyAsync(PharmacyStore pharmacy, CancellationToken ct = default);
    void RemovePharmacy(PharmacyStore pharmacy);
    Task<bool> PharmacyInUseAsync(int id, CancellationToken ct = default);

    Task<IReadOnlyList<PharmacistDto>> GetPharmacistsAsync(CancellationToken ct = default);
    Task<User?> GetPharmacistAsync(int id, CancellationToken ct = default);
    Task<bool> EmailExistsAsync(string email, CancellationToken ct = default);
    Task AddUserAsync(User user, CancellationToken ct = default);
    void RemoveUser(User user);

    Task<Stock?> GetStockAsync(int pharmacyId, int productId, CancellationToken ct = default);
    Task<bool> ProductExistsAsync(int productId, CancellationToken ct = default);
    Task AddStockAsync(Stock stock, CancellationToken ct = default);
}
