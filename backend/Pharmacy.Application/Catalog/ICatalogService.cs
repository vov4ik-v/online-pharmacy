using Pharmacy.Application.Common;

namespace Pharmacy.Application.Catalog;

public interface ICatalogService
{
    Task<PagedResult<ProductListItemDto>> SearchProductsAsync(ProductQuery query, CancellationToken ct = default);
    Task<ProductDetailsDto?> GetProductAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<CategoryNodeDto>> GetCategoryTreeAsync(CancellationToken ct = default);
    Task<IReadOnlyList<ManufacturerListItemDto>> GetManufacturersAsync(CancellationToken ct = default);
}
