namespace Pharmacy.Application.Admin.Network;

public record SavePharmacyCommand(
    string Name,
    string City,
    string Address,
    string Phone,
    string OpeningHours,
    double Latitude,
    double Longitude);

public record AdminPharmacyDto(
    int Id,
    string Name,
    string City,
    string Address,
    string Phone,
    string OpeningHours,
    double Latitude,
    double Longitude,
    int Pharmacists,
    int Positions,
    int ActiveOrders);

public record PharmacistDto(int Id, string Email, string FullName, string? Phone, int PharmacyId, string PharmacyName);

public record CreatePharmacistCommand(string Email, string Password, string FullName, string? Phone, int PharmacyId);

public record UpdatePharmacistCommand(string FullName, string? Phone, int PharmacyId);
