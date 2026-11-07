namespace Pharmacy.Application.Catalog;

public enum ProductSort
{
    Name,
    PriceAsc,
    PriceDesc
}

public record ProductFilter
{
    public string? Search { get; init; }
    public IReadOnlyCollection<int>? CategoryIds { get; init; }
    public int? ManufacturerId { get; init; }
    public decimal? MinPrice { get; init; }
    public decimal? MaxPrice { get; init; }
    public bool? RequiresPrescription { get; init; }
    public bool InStockOnly { get; init; }
    public ProductSort Sort { get; init; } = ProductSort.Name;
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 12;
}
