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
    int Positions,
    int ActiveOrders);
