namespace Pharmacy.Application.Pharmacies;

public record PharmacyDto(
    int Id,
    string Name,
    string City,
    string Address,
    string Phone,
    string OpeningHours,
    double Latitude,
    double Longitude,
    double? DistanceKm);

public record PharmacyAvailabilityDto(PharmacyDto Pharmacy, int Available);
