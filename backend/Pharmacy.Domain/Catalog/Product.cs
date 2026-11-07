using Pharmacy.Domain.Common;
using Pharmacy.Domain.Pharmacies;

namespace Pharmacy.Domain.Catalog;

/// <summary>
/// Товар аптеки. Абстрактний базовий клас для ліків, вітамінів і медичних виробів.
/// У Composite виступає листом дерева каталогу.
/// </summary>
public abstract class Product : Entity, ICatalogComponent
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string? ImageUrl { get; set; }

    /// <summary>Чи відпускається товар лише за рецептом.</summary>
    public bool RequiresPrescription { get; protected set; }

    /// <summary>Товар соціальної програми: на нього діє знижка для соціальної категорії клієнтів.</summary>
    public bool IsSocial { get; set; }

    public int CategoryId { get; set; }
    public Category? Category { get; set; }

    public int ManufacturerId { get; set; }
    public Manufacturer? Manufacturer { get; set; }

    public List<Stock> Stocks { get; set; } = [];

    public abstract ProductType Type { get; }

    public int CountProducts() => 1;

    public IEnumerable<Product> GetProducts() => [this];
}
