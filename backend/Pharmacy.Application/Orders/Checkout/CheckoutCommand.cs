using Pharmacy.Application.Orders.Delivery;
using Pharmacy.Domain.Orders;

namespace Pharmacy.Application.Orders.Checkout;

public record NewPrescriptionData(string Number, string DoctorName, DateOnly IssuedOn, DateOnly ValidUntil);

public record CardData(string Number, string Holder);

public record CheckoutCommand(
    DeliveryRequest Delivery,
    PaymentMethod PaymentMethod,
    CardData? Card,
    decimal BonusesToRedeem,
    int? PrescriptionId,
    NewPrescriptionData? NewPrescription,
    string? Comment);
