using System.ComponentModel.DataAnnotations;
using Pharmacy.Application.Orders;
using Pharmacy.Domain.Orders;

namespace Pharmacy.Api.Contracts;

public class CancelOrderRequest
{
    [Required, StringLength(300, MinimumLength = 3)]
    public string Reason { get; init; } = string.Empty;
}

public class OrderActionRequest : IValidatableObject
{
    [Required]
    public OrderAction? Action { get; init; }

    [StringLength(300)]
    public string? Comment { get; init; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Action == OrderAction.Cancel && string.IsNullOrWhiteSpace(Comment))
            yield return new ValidationResult("Для скасування вкажіть причину.", [nameof(Comment)]);
    }
}

public class AdminOrderSearchRequest
{
    public OrderStatus? Status { get; init; }
    public DeliveryMethod? DeliveryMethod { get; init; }

    [Range(1, int.MaxValue)]
    public int? PharmacyId { get; init; }

    [StringLength(100)]
    public string? Search { get; init; }

    public bool PrescriptionPending { get; init; }

    [Range(1, 10000)]
    public int Page { get; init; } = 1;

    [Range(1, 100)]
    public int PageSize { get; init; } = 20;

    public OrderSearchFilter ToFilter() =>
        new(Status, DeliveryMethod, PharmacyId, string.IsNullOrWhiteSpace(Search) ? null : Search.Trim(), Page, PageSize,
            PrescriptionPending);
}

public class PrescriptionReviewRequest : IValidatableObject
{
    [Required]
    public bool? Approve { get; init; }

    [StringLength(300)]
    public string? Comment { get; init; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Approve == false && string.IsNullOrWhiteSpace(Comment))
            yield return new ValidationResult("Вкажіть причину відхилення рецепта.", [nameof(Comment)]);
    }
}
