using Pharmacy.Domain.Orders;
using Pharmacy.Domain.Pharmacies;

namespace Pharmacy.Application.Orders;

public static class OrderMapper
{
    public static OrderDto ToDto(Order order, PharmacyStore? pickupPharmacy) => new(
        order.Id,
        order.Number,
        order.Status,
        order.CreatedAt,
        new OrderDeliveryDto(
            order.Delivery.Method,
            order.Delivery.City,
            order.Delivery.Address,
            order.Delivery.PharmacyId,
            pickupPharmacy?.Name,
            pickupPharmacy?.Address,
            order.Delivery.RecipientName,
            order.Delivery.RecipientPhone),
        order.Items
            .Select(i => new OrderItemDto(i.ProductId, i.ProductName, i.UnitPrice, i.Quantity, i.Discount, i.LineTotal, i.RequiresPrescription))
            .ToList(),
        order.Subtotal,
        order.Discount,
        order.DeliveryFee,
        order.BonusesRedeemed,
        order.BonusesToAccrue,
        order.Total,
        order.Payment is { } p ? new OrderPaymentDto(p.Method, p.Status, p.Amount, p.PaidAt) : null,
        order.Prescription?.Number,
        order.Prescription is { } rx
            ? new OrderPrescriptionDto(rx.Id, rx.Number, rx.DoctorName, rx.IssuedOn, rx.ValidUntil, rx.Status, rx.ReviewComment)
            : null,
        order.RequiresPrescription,
        order.Comment,
        order.CancellationReason,
        order.CustomerCanCancel,
        order.AvailableActions,
        order.History
            .OrderBy(h => h.ChangedAt)
            .Select(h => new OrderStatusChangeDto(h.FromStatus, h.ToStatus, h.ChangedAt, h.Comment))
            .ToList(),
        order.User?.FullName,
        order.User?.Email);

    public static AdminOrderListItemDto ToAdminListItem(Order order, string? pharmacyName) => new(
        order.Id,
        order.Number,
        order.Status,
        order.CreatedAt,
        order.Delivery.Method,
        order.Delivery.PharmacyId,
        order.User?.FullName ?? string.Empty,
        order.Items.Sum(i => i.Quantity),
        order.Total,
        order.Items.Any(i => i.RequiresPrescription),
        order.Prescription?.Status,
        pharmacyName);

    public static OrderListItemDto ToListItem(Order order) => new(
        order.Id,
        order.Number,
        order.Status,
        order.CreatedAt,
        order.Delivery.Method,
        order.Items.Sum(i => i.Quantity),
        order.Total);
}
