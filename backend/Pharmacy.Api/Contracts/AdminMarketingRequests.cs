using System.ComponentModel.DataAnnotations;
using Pharmacy.Application.Admin.Marketing;
using Pharmacy.Domain.Loyalty;

namespace Pharmacy.Api.Contracts;

public class SavePromotionRequest : IValidatableObject
{
    [Required, StringLength(150, MinimumLength = 3)]
    public string Title { get; init; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; init; }

    [Range(1, 90)]
    public decimal DiscountPercent { get; init; }

    [Range(1, int.MaxValue)]
    public int? ProductId { get; init; }

    [Range(1, int.MaxValue)]
    public int? CategoryId { get; init; }

    [Required]
    public DateTime? StartsAt { get; init; }

    [Required]
    public DateTime? EndsAt { get; init; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (ProductId is not null && CategoryId is not null)
            yield return new ValidationResult("Оберіть або товар, або категорію.", [nameof(ProductId)]);
        if (StartsAt >= EndsAt)
            yield return new ValidationResult("Акція має закінчуватися пізніше, ніж починається.", [nameof(EndsAt)]);
    }

    public SavePromotionCommand ToCommand() =>
        new(Title, Description, DiscountPercent, ProductId, CategoryId, StartsAt!.Value, EndsAt!.Value);
}

public class SetEnabledRequest
{
    [Required]
    public bool? Enabled { get; init; }
}

public class SetCategoryRequest
{
    [Required]
    public CustomerCategory? Category { get; init; }
}

public class AdjustBonusesRequest
{
    [Range(-100000, 100000)]
    public decimal Amount { get; init; }

    [Required, StringLength(150, MinimumLength = 3)]
    public string Reason { get; init; } = string.Empty;
}

public class AdminCustomerSearchRequest
{
    [StringLength(100)]
    public string? Search { get; init; }

    public CustomerCategory? Category { get; init; }

    [Range(1, 10000)]
    public int Page { get; init; } = 1;

    [Range(1, 100)]
    public int PageSize { get; init; } = 20;
}
