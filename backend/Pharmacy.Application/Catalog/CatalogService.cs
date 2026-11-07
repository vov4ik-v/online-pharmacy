using Pharmacy.Application.Common;
using Pharmacy.Domain.Catalog;

namespace Pharmacy.Application.Catalog;

public class CatalogService(ICatalogRepository repository) : ICatalogService
{
    public async Task<PagedResult<ProductListItemDto>> SearchProductsAsync(ProductQuery query, CancellationToken ct = default)
    {
        IReadOnlyCollection<int>? categoryIds = null;
        if (query.CategoryId is { } categoryId)
        {
            var category = FindCategory(await repository.GetCategoryTreeAsync(ct), categoryId);
            categoryIds = category is null ? [] : category.GetSubtreeIds().ToList();
        }

        var filter = new ProductFilter
        {
            Search = string.IsNullOrWhiteSpace(query.Search) ? null : query.Search.Trim(),
            CategoryIds = categoryIds,
            ManufacturerId = query.ManufacturerId,
            MinPrice = query.MinPrice,
            MaxPrice = query.MaxPrice,
            RequiresPrescription = query.RequiresPrescription,
            InStockOnly = query.InStockOnly,
            Sort = query.Sort,
            Page = query.Page,
            PageSize = query.PageSize
        };

        var page = await repository.SearchProductsAsync(filter, ct);
        var items = page.Items.Select(ToListItem).ToList();
        return new PagedResult<ProductListItemDto>(items, page.Page, page.PageSize, page.TotalCount);
    }

    public async Task<ProductDetailsDto?> GetProductAsync(int id, CancellationToken ct = default)
    {
        var product = await repository.GetProductWithDetailsAsync(id, ct);
        if (product is null) return null;

        var categories = await repository.GetCategoryTreeAsync(ct);
        var path = BuildCategoryPath(FindCategory(categories, product.CategoryId));
        var available = product.Stocks.Where(s => s.Available > 0).ToList();

        return new ProductDetailsDto(
            product.Id,
            product.Name,
            product.Type,
            product.Description,
            product.Price,
            product.ImageUrl,
            product.RequiresPrescription,
            product.IsSocial,
            new ManufacturerDto(product.ManufacturerId, product.Manufacturer?.Name ?? "", product.Manufacturer?.Country ?? ""),
            path,
            GetAttributes(product),
            available.Sum(s => s.Available),
            available.Count);
    }

    public async Task<IReadOnlyList<CategoryNodeDto>> GetCategoryTreeAsync(CancellationToken ct = default)
    {
        var roots = await repository.GetCategoryTreeAsync(ct);
        return roots.Select(ToNode).ToList();
    }

    public async Task<IReadOnlyList<ManufacturerListItemDto>> GetManufacturersAsync(CancellationToken ct = default)
    {
        var manufacturers = await repository.GetManufacturersAsync(ct);
        return manufacturers
            .Select(m => new ManufacturerListItemDto(m.Id, m.Name, m.Country, m.Products.Count))
            .ToList();
    }

    private static ProductListItemDto ToListItem(Product p) => new(
        p.Id,
        p.Name,
        p.Type,
        p.Price,
        p.ImageUrl,
        p.RequiresPrescription,
        p.IsSocial,
        p.CategoryId,
        p.Category?.Name ?? "",
        p.Manufacturer?.Name ?? "",
        p.Stocks.Any(s => s.Available > 0));

    private static CategoryNodeDto ToNode(Category c) => new(
        c.Id,
        c.Name,
        c.Slug,
        c.CountProducts(),
        c.Children.OrderBy(x => x.Name).Select(ToNode).ToList());

    private static Category? FindCategory(IEnumerable<Category> nodes, int id)
    {
        foreach (var node in nodes)
        {
            if (node.Id == id) return node;
            var found = FindCategory(node.Children, id);
            if (found is not null) return found;
        }
        return null;
    }

    private static List<CategoryRefDto> BuildCategoryPath(Category? category)
    {
        var path = new List<CategoryRefDto>();
        for (var current = category; current is not null; current = current.Parent)
            path.Insert(0, new CategoryRefDto(current.Id, current.Name, current.Slug));
        return path;
    }

    private static Dictionary<string, string> GetAttributes(Product product) => product switch
    {
        Medicine m => new()
        {
            ["Діюча речовина"] = m.ActiveIngredient,
            ["Форма випуску"] = m.DosageForm,
            ["Дозування"] = m.Strength
        },
        Vitamin v => new()
        {
            ["Склад"] = v.Composition,
            ["Форма випуску"] = v.DosageForm
        },
        MedicalDevice d => d.WarrantyMonths is { } months
            ? new() { ["Призначення"] = d.Purpose, ["Гарантія"] = $"{months} міс." }
            : new() { ["Призначення"] = d.Purpose },
        _ => []
    };
}
