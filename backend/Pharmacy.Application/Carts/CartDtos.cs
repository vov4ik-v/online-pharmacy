namespace Pharmacy.Application.Carts;

public record CartItemDto(
    int ProductId,
    string Name,
    string? ImageUrl,
    string ManufacturerName,
    decimal UnitPrice,
    int Quantity,
    decimal LineTotal,
    bool RequiresPrescription,
    bool IsSocial,
    int Available);

public record CartDto(
    IReadOnlyList<CartItemDto> Items,
    int TotalQuantity,
    decimal Subtotal,
    bool HasPrescriptionItems);
