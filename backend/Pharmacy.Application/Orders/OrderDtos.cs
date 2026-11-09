using Pharmacy.Domain.Orders;

namespace Pharmacy.Application.Orders;

public record OrderItemDto(int ProductId, string Name, decimal UnitPrice, int Quantity, decimal Discount, decimal LineTotal);

public record OrderDeliveryDto(
    DeliveryMethod Method,
    string? City,
    string? Address,
    int? PharmacyId,
    string? PharmacyName,
    string? PharmacyAddress,
    string RecipientName,
    string RecipientPhone);

public record OrderPaymentDto(PaymentMethod Method, PaymentStatus Status, decimal Amount, DateTime? PaidAt);

public record OrderDto(
    int Id,
    string Number,
    OrderStatus Status,
    DateTime CreatedAt,
    OrderDeliveryDto Delivery,
    IReadOnlyList<OrderItemDto> Items,
    decimal Subtotal,
    decimal Discount,
    decimal DeliveryFee,
    decimal BonusesRedeemed,
    decimal BonusesToAccrue,
    decimal Total,
    OrderPaymentDto? Payment,
    string? PrescriptionNumber,
    string? Comment);

public record OrderListItemDto(int Id, string Number, OrderStatus Status, DateTime CreatedAt, DeliveryMethod DeliveryMethod, int ItemsCount, decimal Total);
