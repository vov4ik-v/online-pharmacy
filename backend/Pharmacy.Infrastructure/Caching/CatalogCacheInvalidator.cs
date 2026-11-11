using Microsoft.Extensions.Caching.Memory;
using Pharmacy.Application.Admin.Catalog;

namespace Pharmacy.Infrastructure.Caching;

public class CatalogCacheInvalidator(IMemoryCache cache) : ICatalogCacheInvalidator
{
    public void Invalidate() => CachedCatalogService.Invalidate(cache);
}
