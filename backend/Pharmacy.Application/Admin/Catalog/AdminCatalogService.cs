using Pharmacy.Application.Common;
using Pharmacy.Application.Common.Exceptions;
using Pharmacy.Domain.Catalog;

namespace Pharmacy.Application.Admin.Catalog;

public interface IAdminCatalogService
{
    Task<AdminProductDto> GetProductAsync(int id, CancellationToken ct = default);
    Task<AdminProductDto> CreateProductAsync(SaveProductCommand command, CancellationToken ct = default);
    Task<AdminProductDto> UpdateProductAsync(int id, SaveProductCommand command, CancellationToken ct = default);
    Task DeleteProductAsync(int id, CancellationToken ct = default);

    Task<IReadOnlyList<AdminCategoryDto>> GetCategoriesAsync(CancellationToken ct = default);
    Task<AdminCategoryDto> CreateCategoryAsync(SaveCategoryCommand command, CancellationToken ct = default);
    Task<AdminCategoryDto> UpdateCategoryAsync(int id, SaveCategoryCommand command, CancellationToken ct = default);
    Task DeleteCategoryAsync(int id, CancellationToken ct = default);

    Task<int> CreateManufacturerAsync(SaveManufacturerCommand command, CancellationToken ct = default);
    Task UpdateManufacturerAsync(int id, SaveManufacturerCommand command, CancellationToken ct = default);
    Task DeleteManufacturerAsync(int id, CancellationToken ct = default);
}

public class AdminCatalogService(
    IAdminCatalogRepository repository,
    ICatalogCacheInvalidator cache,
    IUnitOfWork unitOfWork) : IAdminCatalogService
{
    public async Task<AdminProductDto> GetProductAsync(int id, CancellationToken ct = default) =>
        ProductFactory.ToDto(await GetProductOrThrowAsync(id, ct));

    public async Task<AdminProductDto> CreateProductAsync(SaveProductCommand command, CancellationToken ct = default)
    {
        await EnsureReferencesAsync(command, ct);
        var product = ProductFactory.Create(command.Type);
        ProductFactory.Apply(product, command);
        await repository.AddProductAsync(product, ct);
        await SaveAsync(ct);
        return ProductFactory.ToDto(product);
    }

    public async Task<AdminProductDto> UpdateProductAsync(int id, SaveProductCommand command, CancellationToken ct = default)
    {
        var product = await GetProductOrThrowAsync(id, ct);
        if (product.Type != command.Type)
            throw new BusinessRuleException("Тип товару змінити не можна. Створіть новий товар потрібного типу.");
        await EnsureReferencesAsync(command, ct);
        ProductFactory.Apply(product, command);
        await SaveAsync(ct);
        return ProductFactory.ToDto(product);
    }

    public async Task DeleteProductAsync(int id, CancellationToken ct = default)
    {
        var product = await GetProductOrThrowAsync(id, ct);
        if (await repository.ProductHasOrdersAsync(id, ct))
            throw new ConflictException("Товар є в замовленнях, тому його не можна видалити.");
        repository.RemoveProduct(product);
        await SaveAsync(ct);
    }

    public Task<IReadOnlyList<AdminCategoryDto>> GetCategoriesAsync(CancellationToken ct = default) =>
        repository.GetCategoriesAsync(ct);

    public async Task<AdminCategoryDto> CreateCategoryAsync(SaveCategoryCommand command, CancellationToken ct = default)
    {
        var slug = NormalizeSlug(command.Slug);
        if (await repository.SlugExistsAsync(slug, null, ct)) throw new ConflictException($"Категорія зі slug «{slug}» вже існує.");
        if (command.ParentId is { } parentId && await repository.GetCategoryAsync(parentId, ct) is null)
            throw new NotFoundException("Батьківську категорію не знайдено.");

        var category = new Category { Name = command.Name.Trim(), Slug = slug, ParentId = command.ParentId };
        await repository.AddCategoryAsync(category, ct);
        await SaveAsync(ct);
        return await FindCategoryDtoAsync(category.Id, ct);
    }

    public async Task<AdminCategoryDto> UpdateCategoryAsync(int id, SaveCategoryCommand command, CancellationToken ct = default)
    {
        var category = await repository.GetCategoryAsync(id, ct) ?? throw new NotFoundException("Категорію не знайдено.");
        var slug = NormalizeSlug(command.Slug);
        if (await repository.SlugExistsAsync(slug, id, ct)) throw new ConflictException($"Категорія зі slug «{slug}» вже існує.");

        if (command.ParentId is { } parentId)
        {
            var parents = await repository.GetCategoryParentsAsync(ct);
            if (!parents.ContainsKey(parentId)) throw new NotFoundException("Батьківську категорію не знайдено.");
            for (int? current = parentId; current is { } c; current = parents[c])
                if (c == id) throw new BusinessRuleException("Категорію не можна вкласти саму в себе або у свою підкатегорію.");
        }

        category.Name = command.Name.Trim();
        category.Slug = slug;
        category.ParentId = command.ParentId;
        await SaveAsync(ct);
        return await FindCategoryDtoAsync(id, ct);
    }

    public async Task DeleteCategoryAsync(int id, CancellationToken ct = default)
    {
        var category = await repository.GetCategoryAsync(id, ct) ?? throw new NotFoundException("Категорію не знайдено.");
        if (await repository.CategoryHasProductsOrChildrenAsync(id, ct))
            throw new ConflictException("Спершу перенесіть товари та підкатегорії з цієї категорії.");
        repository.RemoveCategory(category);
        await SaveAsync(ct);
    }

    public async Task<int> CreateManufacturerAsync(SaveManufacturerCommand command, CancellationToken ct = default)
    {
        if (await repository.ManufacturerNameExistsAsync(command.Name.Trim(), null, ct))
            throw new ConflictException("Виробник з такою назвою вже існує.");
        var manufacturer = new Manufacturer { Name = command.Name.Trim(), Country = command.Country.Trim() };
        await repository.AddManufacturerAsync(manufacturer, ct);
        await SaveAsync(ct);
        return manufacturer.Id;
    }

    public async Task UpdateManufacturerAsync(int id, SaveManufacturerCommand command, CancellationToken ct = default)
    {
        var manufacturer = await repository.GetManufacturerAsync(id, ct) ?? throw new NotFoundException("Виробника не знайдено.");
        if (await repository.ManufacturerNameExistsAsync(command.Name.Trim(), id, ct))
            throw new ConflictException("Виробник з такою назвою вже існує.");
        manufacturer.Name = command.Name.Trim();
        manufacturer.Country = command.Country.Trim();
        await SaveAsync(ct);
    }

    public async Task DeleteManufacturerAsync(int id, CancellationToken ct = default)
    {
        var manufacturer = await repository.GetManufacturerAsync(id, ct) ?? throw new NotFoundException("Виробника не знайдено.");
        if (await repository.ManufacturerHasProductsAsync(id, ct))
            throw new ConflictException("У виробника є товари, тому його не можна видалити.");
        repository.RemoveManufacturer(manufacturer);
        await SaveAsync(ct);
    }

    private async Task<Product> GetProductOrThrowAsync(int id, CancellationToken ct) =>
        await repository.GetProductAsync(id, ct) ?? throw new NotFoundException($"Товар з id {id} не знайдено.");

    private async Task EnsureReferencesAsync(SaveProductCommand command, CancellationToken ct)
    {
        if (await repository.GetCategoryAsync(command.CategoryId, ct) is null) throw new NotFoundException("Категорію не знайдено.");
        if (await repository.GetManufacturerAsync(command.ManufacturerId, ct) is null) throw new NotFoundException("Виробника не знайдено.");
        if (command.RequiresPrescription && command.Type != ProductType.Medicine)
            throw new BusinessRuleException("За рецептом можуть відпускатися лише лікарські засоби.");
    }

    private async Task<AdminCategoryDto> FindCategoryDtoAsync(int id, CancellationToken ct) =>
        (await repository.GetCategoriesAsync(ct)).First(c => c.Id == id);

    private async Task SaveAsync(CancellationToken ct)
    {
        await unitOfWork.SaveChangesAsync(ct);
        cache.Invalidate();
    }

    private static string NormalizeSlug(string slug) => slug.Trim().ToLowerInvariant();
}
