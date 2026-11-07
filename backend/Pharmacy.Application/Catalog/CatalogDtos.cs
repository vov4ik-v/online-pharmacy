using Pharmacy.Domain.Catalog;

namespace Pharmacy.Application.Catalog;

public record ProductListItemDto(
    int Id,
    string Name,
    ProductType Type,
    decimal Price,
    string? ImageUrl,
    bool RequiresPrescription,
    bool IsSocial,
    int CategoryId,
    string CategoryName,
    string ManufacturerName,
    bool InStock);

public record ProductDetailsDto(
    int Id,
    string Name,
    ProductType Type,
    string Description,
    decimal Price,
    string? ImageUrl,
    bool RequiresPrescription,
    bool IsSocial,
    ManufacturerDto Manufacturer,
    IReadOnlyList<CategoryRefDto> CategoryPath,
    IReadOnlyDictionary<string, string> Attributes,
    int TotalAvailable,
    int PharmaciesInStock);

public record CategoryRefDto(int Id, string Name, string Slug);

public record CategoryNodeDto(int Id, string Name, string Slug, int ProductCount, IReadOnlyList<CategoryNodeDto> Children);

public record ManufacturerDto(int Id, string Name, string Country);

public record ManufacturerListItemDto(int Id, string Name, string Country, int ProductCount);
