using Pharmacy.Domain.Catalog;

namespace Pharmacy.Application.Admin.Catalog;

public static class ProductFactory
{
    public static Product Create(ProductType type) => type switch
    {
        ProductType.Medicine => new Medicine(),
        ProductType.Vitamin => new Vitamin(),
        ProductType.MedicalDevice => new MedicalDevice(),
        _ => throw new ArgumentOutOfRangeException(nameof(type))
    };

    public static void Apply(Product product, SaveProductCommand c)
    {
        product.Name = c.Name.Trim();
        product.Description = c.Description?.Trim() ?? string.Empty;
        product.Price = c.Price;
        product.ImageUrl = string.IsNullOrWhiteSpace(c.ImageUrl) ? null : c.ImageUrl.Trim();
        product.CategoryId = c.CategoryId;
        product.ManufacturerId = c.ManufacturerId;
        product.IsSocial = c.IsSocial;

        switch (product)
        {
            case Medicine m:
                m.ActiveIngredient = c.ActiveIngredient?.Trim() ?? string.Empty;
                m.DosageForm = c.DosageForm?.Trim() ?? string.Empty;
                m.Strength = c.Strength?.Trim() ?? string.Empty;
                m.SetPrescriptionRequired(c.RequiresPrescription);
                break;
            case Vitamin v:
                v.Composition = c.Composition?.Trim() ?? string.Empty;
                v.DosageForm = c.DosageForm?.Trim() ?? string.Empty;
                break;
            case MedicalDevice d:
                d.Purpose = c.Purpose?.Trim() ?? string.Empty;
                d.WarrantyMonths = c.WarrantyMonths;
                break;
        }
    }

    public static AdminProductDto ToDto(Product p) => new(
        p.Id,
        p.Type,
        p.Name,
        p.Description,
        p.Price,
        p.ImageUrl,
        p.CategoryId,
        p.ManufacturerId,
        p.IsSocial,
        p.RequiresPrescription,
        (p as Medicine)?.ActiveIngredient,
        p switch { Medicine m => m.DosageForm, Vitamin v => v.DosageForm, _ => null },
        (p as Medicine)?.Strength,
        (p as Vitamin)?.Composition,
        (p as MedicalDevice)?.Purpose,
        (p as MedicalDevice)?.WarrantyMonths);
}
