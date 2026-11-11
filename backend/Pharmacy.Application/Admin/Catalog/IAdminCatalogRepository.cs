using Pharmacy.Domain.Catalog;

namespace Pharmacy.Application.Admin.Catalog;

public interface IAdminCatalogRepository
{
    Task<Product?> GetProductAsync(int id, CancellationToken ct = default);
    Task AddProductAsync(Product product, CancellationToken ct = default);
    void RemoveProduct(Product product);
    Task<bool> ProductHasOrdersAsync(int productId, CancellationToken ct = default);

    Task<IReadOnlyList<AdminCategoryDto>> GetCategoriesAsync(CancellationToken ct = default);
    Task<Category?> GetCategoryAsync(int id, CancellationToken ct = default);
    Task<bool> SlugExistsAsync(string slug, int? exceptId, CancellationToken ct = default);
    Task<bool> CategoryHasProductsOrChildrenAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyDictionary<int, int?>> GetCategoryParentsAsync(CancellationToken ct = default);
    Task AddCategoryAsync(Category category, CancellationToken ct = default);
    void RemoveCategory(Category category);

    Task<Manufacturer?> GetManufacturerAsync(int id, CancellationToken ct = default);
    Task<bool> ManufacturerNameExistsAsync(string name, int? exceptId, CancellationToken ct = default);
    Task<bool> ManufacturerHasProductsAsync(int id, CancellationToken ct = default);
    Task AddManufacturerAsync(Manufacturer manufacturer, CancellationToken ct = default);
    void RemoveManufacturer(Manufacturer manufacturer);
}

public interface ICatalogCacheInvalidator
{
    void Invalidate();
}
