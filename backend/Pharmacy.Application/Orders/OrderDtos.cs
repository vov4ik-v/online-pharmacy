using Pharmacy.Domain.Orders;
using Pharmacy.Domain.Prescriptions;

namespace Pharmacy.Application.Orders;

public record OrderItemDto(
    int ProductId,
    string Name,
    decimal UnitPrice,
    int Quantity,
    decimal Discount,
    decimal LineTotal,
    bool RequiresPrescription);

public record OrderDeliveryDto(
    DeliveryMethod Method,
    string? City,
    string? Address,
    int? PharmacyId,
    string? PharmacyName,
    string? PharmacyAddress,
    string RecipientName,
    string RecipientPhone);

public record OrderStatusChangeDto(OrderStatus? From, OrderStatus To, DateTime ChangedAt, string? Comment);

public record OrderPrescriptionDto(
    int Id,
    string Number,
    string DoctorName,
    DateOnly IssuedOn,
    DateOnly ValidUntil,
    PrescriptionStatus Status,
    string? ReviewComment);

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
    OrderPrescriptionDto? Prescription,
    bool RequiresPrescription,
    string? Comment,
    string? CancellationReason,
    bool CanCancel,
    IReadOnlyList<OrderAction> AvailableActions,
    IReadOnlyList<OrderStatusChangeDto> History,
    string? CustomerName = null,
    string? CustomerEmail = null);

public record OrderListItemDto(int Id, string Number, OrderStatus Status, DateTime CreatedAt, DeliveryMethod DeliveryMethod, int ItemsCount, decimal Total);

public record AdminOrderListItemDto(
    int Id,
    string Number,
    OrderStatus Status,
    DateTime CreatedAt,
    DeliveryMethod DeliveryMethod,
    int? PharmacyId,
    string CustomerName,
    int ItemsCount,
    decimal Total,
    bool RequiresPrescription,
    PrescriptionStatus? PrescriptionStatus,
    string? PharmacyName);
