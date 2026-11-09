using Pharmacy.Domain.Orders;

namespace Pharmacy.Application.Orders.Delivery;

public record DeliveryRequest(
    DeliveryMethod Method,
    int? PharmacyId,
    string? City,
    string? Address,
    string RecipientName,
    string RecipientPhone);

public record DeliveryEstimate(string Description, DateTime ExpectedBy);
