using Microsoft.EntityFrameworkCore;
using Pharmacy.Application.Admin.Catalog;
using Pharmacy.Domain.Catalog;

namespace Pharmacy.Infrastructure.Persistence.Repositories;

public class AdminCatalogRepository(PharmacyDbContext db) : IAdminCatalogRepository
{
    public Task<Product?> GetProductAsync(int id, CancellationToken ct = default) =>
        db.Products.FirstOrDefaultAsync(p => p.Id == id, ct);

    public async Task AddProductAsync(Product product, CancellationToken ct = default) => await db.Products.AddAsync(product, ct);

    public void RemoveProduct(Product product) => db.Products.Remove(product);

    public Task<bool> ProductHasOrdersAsync(int productId, CancellationToken ct = default) =>
        db.OrderItems.AnyAsync(i => i.ProductId == productId, ct);

    public async Task<IReadOnlyList<AdminCategoryDto>> GetCategoriesAsync(CancellationToken ct = default) =>
        await db.Categories
            .AsNoTracking()
            .OrderBy(c => c.ParentId ?? c.Id).ThenBy(c => c.ParentId != null).ThenBy(c => c.Name)
            .Select(c => new AdminCategoryDto(c.Id, c.Name, c.Slug, c.ParentId, c.Products.Count, c.Children.Count))
            .ToListAsync(ct);

    public Task<Category?> GetCategoryAsync(int id, CancellationToken ct = default) =>
        db.Categories.FirstOrDefaultAsync(c => c.Id == id, ct);

    public Task<bool> SlugExistsAsync(string slug, int? exceptId, CancellationToken ct = default) =>
        db.Categories.AnyAsync(c => c.Slug == slug && c.Id != exceptId, ct);

    public Task<bool> CategoryHasProductsOrChildrenAsync(int id, CancellationToken ct = default) =>
        db.Categories.AnyAsync(c => c.Id == id && (c.Products.Any() || c.Children.Any()), ct);

    public async Task<IReadOnlyDictionary<int, int?>> GetCategoryParentsAsync(CancellationToken ct = default) =>
        await db.Categories.AsNoTracking().ToDictionaryAsync(c => c.Id, c => c.ParentId, ct);

    public async Task AddCategoryAsync(Category category, CancellationToken ct = default) => await db.Categories.AddAsync(category, ct);

    public void RemoveCategory(Category category) => db.Categories.Remove(category);

    public Task<Manufacturer?> GetManufacturerAsync(int id, CancellationToken ct = default) =>
        db.Manufacturers.FirstOrDefaultAsync(m => m.Id == id, ct);

    public Task<bool> ManufacturerNameExistsAsync(string name, int? exceptId, CancellationToken ct = default) =>
        db.Manufacturers.AnyAsync(m => m.Name.ToLower() == name.ToLower() && m.Id != exceptId, ct);

    public Task<bool> ManufacturerHasProductsAsync(int id, CancellationToken ct = default) =>
        db.Products.AnyAsync(p => p.ManufacturerId == id, ct);

    public async Task AddManufacturerAsync(Manufacturer manufacturer, CancellationToken ct = default) =>
        await db.Manufacturers.AddAsync(manufacturer, ct);

    public void RemoveManufacturer(Manufacturer manufacturer) => db.Manufacturers.Remove(manufacturer);
}
