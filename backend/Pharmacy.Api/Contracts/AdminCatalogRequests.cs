using System.ComponentModel.DataAnnotations;
using Pharmacy.Application.Admin.Catalog;
using Pharmacy.Domain.Catalog;

namespace Pharmacy.Api.Contracts;

public class SaveProductRequest
{
    [Required]
    public ProductType? Type { get; init; }

    [Required, StringLength(200, MinimumLength = 2)]
    public string Name { get; init; } = string.Empty;

    [StringLength(2000)]
    public string? Description { get; init; }

    [Range(0.01, 1_000_000)]
    public decimal Price { get; init; }

    [StringLength(500), Url]
    public string? ImageUrl { get; init; }

    [Range(1, int.MaxValue)]
    public int CategoryId { get; init; }

    [Range(1, int.MaxValue)]
    public int ManufacturerId { get; init; }

    public bool IsSocial { get; init; }
    public bool RequiresPrescription { get; init; }

    [StringLength(200)]
    public string? ActiveIngredient { get; init; }

    [StringLength(100)]
    public string? DosageForm { get; init; }

    [StringLength(50)]
    public string? Strength { get; init; }

    [StringLength(500)]
    public string? Composition { get; init; }

    [StringLength(300)]
    public string? Purpose { get; init; }

    [Range(0, 120)]
    public int? WarrantyMonths { get; init; }

    public SaveProductCommand ToCommand() => new(
        Type!.Value, Name, Description ?? string.Empty, Price, ImageUrl, CategoryId, ManufacturerId, IsSocial,
        RequiresPrescription, ActiveIngredient, DosageForm, Strength, Composition, Purpose, WarrantyMonths);
}

public class SaveCategoryRequest
{
    [Required, StringLength(100, MinimumLength = 2)]
    public string Name { get; init; } = string.Empty;

    [Required, StringLength(100), RegularExpression("^[a-zA-Z0-9-]+$", ErrorMessage = "Slug: лише латинські літери, цифри та дефіс.")]
    public string Slug { get; init; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int? ParentId { get; init; }

    public SaveCategoryCommand ToCommand() => new(Name, Slug, ParentId);
}

public class SaveManufacturerRequest
{
    [Required, StringLength(150, MinimumLength = 2)]
    public string Name { get; init; } = string.Empty;

    [Required, StringLength(80)]
    public string Country { get; init; } = string.Empty;

    public SaveManufacturerCommand ToCommand() => new(Name, Country);
}
