using Pharmacy.Application.Common;
using Pharmacy.Application.Common.Exceptions;
using Pharmacy.Domain.Common;
using Pharmacy.Domain.Pharmacies;

namespace Pharmacy.Application.Pharmacies;

public class PharmacyService(IPharmacyRepository repository, IGeoDistanceCalculator distanceCalculator) : IPharmacyService
{
    public async Task<PharmacyDto> GetPharmacyAsync(int id, CancellationToken ct = default)
    {
        var pharmacy = await repository.GetByIdAsync(id, ct)
            ?? throw new NotFoundException("Аптеку не знайдено.");
        return ToDto(pharmacy, null);
    }

    public async Task<IReadOnlyList<PharmacyDto>> GetPharmaciesAsync(GeoPoint? near, CancellationToken ct = default)
    {
        var pharmacies = await repository.GetAllAsync(ct);
        return pharmacies
            .Select(p => ToDto(p, near))
            .OrderBy(p => p.DistanceKm ?? double.MaxValue)
            .ThenBy(p => p.Name)
            .ToList();
    }

    public async Task<IReadOnlyList<PharmacyAvailabilityDto>> GetProductAvailabilityAsync(int productId, GeoPoint? near, CancellationToken ct = default)
    {
        var stocks = await repository.GetAvailableStocksAsync(productId, ct);
        return stocks
            .Select(s => new PharmacyAvailabilityDto(ToDto(s.Pharmacy!, near), s.Available))
            .OrderBy(a => a.Pharmacy.DistanceKm ?? double.MaxValue)
            .ThenBy(a => a.Pharmacy.Name)
            .ToList();
    }

    private PharmacyDto ToDto(PharmacyStore p, GeoPoint? near) => new(
        p.Id,
        p.Name,
        p.City,
        p.Address,
        p.Phone,
        p.OpeningHours,
        p.Latitude,
        p.Longitude,
        near is { } point ? Math.Round(distanceCalculator.DistanceInKilometers(point, p.Location), 2) : null);
}
