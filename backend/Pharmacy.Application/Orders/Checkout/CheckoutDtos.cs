using Pharmacy.Application.Orders.Validation;
using Pharmacy.Domain.Orders;

namespace Pharmacy.Application.Orders.Checkout;

public record DeliveryOptionDto(DeliveryMethod Method, string Name, decimal Fee, string Estimate);

public record CheckoutPreviewLineDto(
    int ProductId,
    string Name,
    decimal UnitPrice,
    int Quantity,
    decimal Discount,
    string? PromotionTitle,
    decimal Total,
    bool RequiresPrescription);

public record CheckoutPreviewDto(
    IReadOnlyList<CheckoutPreviewLineDto> Lines,
    decimal Subtotal,
    decimal PromotionDiscount,
    decimal LoyaltyDiscount,
    decimal BonusBalance,
    decimal MaxBonusesToRedeem,
    decimal BonusesRedeemed,
    decimal DeliveryFee,
    decimal Total,
    decimal BonusesToAccrue,
    bool RequiresPrescription,
    IReadOnlyList<DeliveryOptionDto> DeliveryOptions,
    IReadOnlyList<CheckoutIssue> Issues);
