using Pharmacy.Domain.Loyalty;

namespace Pharmacy.Application.Carts;

public record CartItemDto(
    int ProductId,
    string Name,
    string? ImageUrl,
    string ManufacturerName,
    decimal UnitPrice,
    int Quantity,
    decimal LineTotal,
    decimal Discount,
    string? PromotionTitle,
    bool RequiresPrescription,
    bool IsSocial,
    int Available);

public record CartLoyaltyDto(
    CustomerCategory Category,
    string CategoryName,
    string DiscountDescription,
    decimal BonusAccrualRate,
    decimal BonusToAccrue,
    decimal CourierFee,
    decimal? FreeDeliveryFrom);

public record CartDto(
    IReadOnlyList<CartItemDto> Items,
    int TotalQuantity,
    decimal Subtotal,
    decimal PromotionDiscount,
    decimal LoyaltyDiscount,
    decimal Discount,
    decimal Total,
    bool HasPrescriptionItems,
    CartLoyaltyDto Loyalty);
