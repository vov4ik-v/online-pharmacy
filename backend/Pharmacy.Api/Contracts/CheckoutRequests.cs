using System.ComponentModel.DataAnnotations;
using Pharmacy.Application.Orders.Checkout;
using Pharmacy.Application.Orders.Delivery;
using Pharmacy.Domain.Orders;

namespace Pharmacy.Api.Contracts;

public class DeliveryRequestBody
{
    [Required]
    public DeliveryMethod? Method { get; init; }

    [Range(1, int.MaxValue)]
    public int? PharmacyId { get; init; }

    [StringLength(80)]
    public string? City { get; init; }

    [StringLength(250)]
    public string? Address { get; init; }

    [StringLength(150)]
    public string RecipientName { get; init; } = string.Empty;

    [StringLength(30)]
    public string RecipientPhone { get; init; } = string.Empty;

    public DeliveryRequest ToRequest() =>
        new(Method!.Value, PharmacyId, City, Address, RecipientName, RecipientPhone);
}

public class NewPrescriptionBody
{
    [Required, StringLength(50)]
    public string Number { get; init; } = string.Empty;

    [Required, StringLength(150)]
    public string DoctorName { get; init; } = string.Empty;

    [Required]
    public DateOnly? IssuedOn { get; init; }

    [Required]
    public DateOnly? ValidUntil { get; init; }

    public NewPrescriptionData ToData() => new(Number, DoctorName, IssuedOn!.Value, ValidUntil!.Value);
}

public class CardBody
{
    [Required, StringLength(23, MinimumLength = 12)]
    public string Number { get; init; } = string.Empty;

    [Required, StringLength(100)]
    public string Holder { get; init; } = string.Empty;
}

public class CheckoutRequest : IValidatableObject
{
    [Required]
    public DeliveryRequestBody? Delivery { get; init; }

    public PaymentMethod PaymentMethod { get; init; } = PaymentMethod.CashOnDelivery;

    public CardBody? Card { get; init; }

    [Range(0, 100000)]
    public decimal BonusesToRedeem { get; init; }

    [Range(1, int.MaxValue)]
    public int? PrescriptionId { get; init; }

    public NewPrescriptionBody? NewPrescription { get; init; }

    [StringLength(500)]
    public string? Comment { get; init; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (PrescriptionId is not null && NewPrescription is not null)
            yield return new ValidationResult("Оберіть збережений рецепт або введіть новий, але не обидва.", [nameof(PrescriptionId)]);
    }

    public CheckoutCommand ToCommand() => new(
        Delivery!.ToRequest(),
        PaymentMethod,
        Card is null ? null : new CardData(Card.Number, Card.Holder),
        BonusesToRedeem,
        PrescriptionId,
        NewPrescription?.ToData(),
        Comment);
}
