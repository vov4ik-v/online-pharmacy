using Pharmacy.Application.Orders.Delivery;
using Pharmacy.Domain.Orders;

namespace Pharmacy.Application.Orders.Checkout;

public record NewPrescriptionData(string Number, string DoctorName, DateOnly IssuedOn, DateOnly ValidUntil);

public record CheckoutCommand(
    DeliveryRequest Delivery,
    PaymentMethod PaymentMethod,
    decimal BonusesToRedeem,
    int? PrescriptionId,
    NewPrescriptionData? NewPrescription,
    string? Comment);
