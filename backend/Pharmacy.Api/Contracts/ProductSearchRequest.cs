using System.ComponentModel.DataAnnotations;
using Pharmacy.Application.Catalog;

namespace Pharmacy.Api.Contracts;

public class ProductSearchRequest : IValidatableObject
{
    [StringLength(100)]
    public string? Search { get; init; }

    [Range(1, int.MaxValue)]
    public int? CategoryId { get; init; }

    [Range(1, int.MaxValue)]
    public int? ManufacturerId { get; init; }

    [Range(0, 1_000_000)]
    public decimal? MinPrice { get; init; }

    [Range(0, 1_000_000)]
    public decimal? MaxPrice { get; init; }

    public bool? Prescription { get; init; }

    public bool InStock { get; init; }

    public ProductSort Sort { get; init; } = ProductSort.Name;

    [Range(1, int.MaxValue)]
    public int Page { get; init; } = 1;

    [Range(1, 48)]
    public int PageSize { get; init; } = 12;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (MinPrice is { } min && MaxPrice is { } max && min > max)
            yield return new ValidationResult("Мінімальна ціна не може бути більшою за максимальну.", [nameof(MinPrice), nameof(MaxPrice)]);
    }

    public ProductQuery ToQuery() => new()
    {
        Search = Search,
        CategoryId = CategoryId,
        ManufacturerId = ManufacturerId,
        MinPrice = MinPrice,
        MaxPrice = MaxPrice,
        RequiresPrescription = Prescription,
        InStockOnly = InStock,
        Sort = Sort,
        Page = Page,
        PageSize = PageSize
    };
}
