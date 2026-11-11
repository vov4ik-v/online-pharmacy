using Pharmacy.Domain.Catalog;

namespace Pharmacy.Application.Admin.Catalog;

public record AdminProductDto(
    int Id,
    ProductType Type,
    string Name,
    string Description,
    decimal Price,
    string? ImageUrl,
    int CategoryId,
    int ManufacturerId,
    bool IsSocial,
    bool RequiresPrescription,
    string? ActiveIngredient,
    string? DosageForm,
    string? Strength,
    string? Composition,
    string? Purpose,
    int? WarrantyMonths);

public record SaveProductCommand(
    ProductType Type,
    string Name,
    string Description,
    decimal Price,
    string? ImageUrl,
    int CategoryId,
    int ManufacturerId,
    bool IsSocial,
    bool RequiresPrescription,
    string? ActiveIngredient,
    string? DosageForm,
    string? Strength,
    string? Composition,
    string? Purpose,
    int? WarrantyMonths);

public record SaveCategoryCommand(string Name, string Slug, int? ParentId);

public record SaveManufacturerCommand(string Name, string Country);

public record AdminCategoryDto(int Id, string Name, string Slug, int? ParentId, int ProductCount, int ChildCount);
