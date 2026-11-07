using Microsoft.Extensions.Caching.Memory;
using Pharmacy.Application.Catalog;
using Pharmacy.Application.Common;

namespace Pharmacy.Infrastructure.Caching;

public class CachedCatalogService(CatalogService inner, IMemoryCache cache) : ICatalogService
{
    public const string CategoryTreeKey = "catalog:category-tree";
    public const string ManufacturersKey = "catalog:manufacturers";
    private static readonly TimeSpan Lifetime = TimeSpan.FromMinutes(10);

    public Task<PagedResult<ProductListItemDto>> SearchProductsAsync(ProductQuery query, CancellationToken ct = default) =>
        inner.SearchProductsAsync(query, ct);

    public Task<ProductDetailsDto?> GetProductAsync(int id, CancellationToken ct = default) =>
        inner.GetProductAsync(id, ct);

    public async Task<IReadOnlyList<CategoryNodeDto>> GetCategoryTreeAsync(CancellationToken ct = default) =>
        await cache.GetOrCreateAsync(CategoryTreeKey, entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = Lifetime;
            return inner.GetCategoryTreeAsync(ct);
        }) ?? [];

    public async Task<IReadOnlyList<ManufacturerListItemDto>> GetManufacturersAsync(CancellationToken ct = default) =>
        await cache.GetOrCreateAsync(ManufacturersKey, entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = Lifetime;
            return inner.GetManufacturersAsync(ct);
        }) ?? [];

    public static void Invalidate(IMemoryCache cache)
    {
        cache.Remove(CategoryTreeKey);
        cache.Remove(ManufacturersKey);
    }
}
