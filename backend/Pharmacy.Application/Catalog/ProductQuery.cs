namespace Pharmacy.Application.Catalog;

public record ProductQuery
{
    public string? Search { get; init; }
    public int? CategoryId { get; init; }
    public int? ManufacturerId { get; init; }
    public decimal? MinPrice { get; init; }
    public decimal? MaxPrice { get; init; }
    public bool? RequiresPrescription { get; init; }
    public bool InStockOnly { get; init; }
    public ProductSort Sort { get; init; } = ProductSort.Name;
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 12;
}
