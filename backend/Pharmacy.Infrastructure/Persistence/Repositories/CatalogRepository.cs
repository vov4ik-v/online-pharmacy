using Microsoft.EntityFrameworkCore;
using Pharmacy.Application.Catalog;
using Pharmacy.Application.Common;
using Pharmacy.Domain.Catalog;

namespace Pharmacy.Infrastructure.Persistence.Repositories;

public class CatalogRepository(PharmacyDbContext db) : ICatalogRepository
{
    public async Task<PagedResult<Product>> SearchProductsAsync(ProductFilter filter, CancellationToken ct = default)
    {
        IQueryable<Product> query = db.Products.AsNoTracking();

        if (filter.Search is { } search)
        {
            var pattern = $"%{search}%";
            query = query.Where(p =>
                EF.Functions.ILike(p.Name, pattern) ||
                (p is Medicine && EF.Functions.ILike(((Medicine)p).ActiveIngredient, pattern)));
        }

        if (filter.CategoryIds is { } categoryIds)
            query = query.Where(p => categoryIds.Contains(p.CategoryId));

        if (filter.ManufacturerId is { } manufacturerId)
            query = query.Where(p => p.ManufacturerId == manufacturerId);

        if (filter.MinPrice is { } minPrice)
            query = query.Where(p => p.Price >= minPrice);

        if (filter.MaxPrice is { } maxPrice)
            query = query.Where(p => p.Price <= maxPrice);

        if (filter.RequiresPrescription is { } prescription)
            query = query.Where(p => p.RequiresPrescription == prescription);

        if (filter.InStockOnly)
            query = query.Where(p => p.Stocks.Any(s => s.Quantity - s.Reserved > 0));

        var total = await query.CountAsync(ct);

        query = filter.Sort switch
        {
            ProductSort.PriceAsc => query.OrderBy(p => p.Price).ThenBy(p => p.Name),
            ProductSort.PriceDesc => query.OrderByDescending(p => p.Price).ThenBy(p => p.Name),
            _ => query.OrderBy(p => p.Name)
        };

        var items = await query
            .Include(p => p.Category)
            .Include(p => p.Manufacturer)
            .Include(p => p.Stocks)
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .AsSplitQuery()
            .ToListAsync(ct);

        return new PagedResult<Product>(items, filter.Page, filter.PageSize, total);
    }

    public Task<Product?> GetProductWithDetailsAsync(int id, CancellationToken ct = default) =>
        db.Products
            .AsNoTracking()
            .Include(p => p.Manufacturer)
            .Include(p => p.Stocks)
            .FirstOrDefaultAsync(p => p.Id == id, ct);

    public async Task<IReadOnlyList<Category>> GetCategoryTreeAsync(CancellationToken ct = default)
    {
        var all = await db.Categories
            .AsNoTrackingWithIdentityResolution()
            .Include(c => c.Products)
            .ToListAsync(ct);

        return all.Where(c => c.IsRoot).OrderBy(c => c.Id).ToList();
    }

    public async Task<IReadOnlyList<Manufacturer>> GetManufacturersAsync(CancellationToken ct = default) =>
        await db.Manufacturers
            .AsNoTracking()
            .Include(m => m.Products)
            .OrderBy(m => m.Name)
            .ToListAsync(ct);
}
