using Pharmacy.Domain.Common;

namespace Pharmacy.Application.Pharmacies;

public interface IPharmacyService
{
    Task<PharmacyDto> GetPharmacyAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<PharmacyDto>> GetPharmaciesAsync(GeoPoint? near, CancellationToken ct = default);
    Task<IReadOnlyList<PharmacyAvailabilityDto>> GetProductAvailabilityAsync(int productId, GeoPoint? near, CancellationToken ct = default);
}
