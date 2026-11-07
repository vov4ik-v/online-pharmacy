using Pharmacy.Application.Common;
using Pharmacy.Domain.Catalog;

namespace Pharmacy.Application.Catalog;

public interface ICatalogRepository
{
    Task<PagedResult<Product>> SearchProductsAsync(ProductFilter filter, CancellationToken ct = default);
    Task<Product?> GetProductWithDetailsAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<Category>> GetCategoryTreeAsync(CancellationToken ct = default);
    Task<IReadOnlyList<Manufacturer>> GetManufacturersAsync(CancellationToken ct = default);
}
