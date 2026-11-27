using Pharmacy.Application.Common;
using Pharmacy.Application.Common.Exceptions;
using Pharmacy.Application.Events;
using Pharmacy.Application.Inventory;
using Pharmacy.Domain.Common;
using Pharmacy.Domain.Pharmacies;

namespace Pharmacy.Application.Admin.Network;

public interface IAdminNetworkService
{
    Task<IReadOnlyList<AdminPharmacyDto>> GetPharmaciesAsync(CancellationToken ct = default);
    Task<int> CreatePharmacyAsync(SavePharmacyCommand command, CancellationToken ct = default);
    Task UpdatePharmacyAsync(int id, SavePharmacyCommand command, CancellationToken ct = default);
    Task DeletePharmacyAsync(int id, CancellationToken ct = default);

    Task<PharmacyStockItemDto> SetStockAsync(int pharmacyId, int productId, int quantity, CancellationToken ct = default);
}

public class AdminNetworkService(
    IAdminNetworkRepository repository,
    IDomainEventPublisher events,
    IUnitOfWork unitOfWork) : IAdminNetworkService
{
    public Task<IReadOnlyList<AdminPharmacyDto>> GetPharmaciesAsync(CancellationToken ct = default) =>
        repository.GetPharmaciesAsync(ct);

    public async Task<int> CreatePharmacyAsync(SavePharmacyCommand command, CancellationToken ct = default)
    {
        var pharmacy = new PharmacyStore();
        Apply(pharmacy, command);
        await repository.AddPharmacyAsync(pharmacy, ct);
        await unitOfWork.SaveChangesAsync(ct);
        return pharmacy.Id;
    }

    public async Task UpdatePharmacyAsync(int id, SavePharmacyCommand command, CancellationToken ct = default)
    {
        var pharmacy = await repository.GetPharmacyAsync(id, ct) ?? throw new NotFoundException("Аптеку не знайдено.");
        Apply(pharmacy, command);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task DeletePharmacyAsync(int id, CancellationToken ct = default)
    {
        var pharmacy = await repository.GetPharmacyAsync(id, ct) ?? throw new NotFoundException("Аптеку не знайдено.");
        if (await repository.PharmacyInUseAsync(id, ct))
            throw new ConflictException("В аптеці є замовлення, тому її не можна видалити.");
        repository.RemovePharmacy(pharmacy);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task<PharmacyStockItemDto> SetStockAsync(int pharmacyId, int productId, int quantity, CancellationToken ct = default)
    {
        var pharmacy = await EnsurePharmacyAsync(pharmacyId, ct);
        if (!await repository.ProductExistsAsync(productId, ct)) throw new NotFoundException("Товар не знайдено.");

        var stock = await repository.GetStockAsync(pharmacyId, productId, ct);
        var wasAvailable = stock is { Available: > 0 };
        try
        {
            if (stock is null)
            {
                stock = Stock.Create(pharmacyId, productId, quantity);
                await repository.AddStockAsync(stock, ct);
            }
            else stock.SetQuantity(quantity);
        }
        catch (DomainException e)
        {
            throw new BusinessRuleException(e.Message);
        }

        await unitOfWork.SaveChangesAsync(ct);
        stock = await repository.GetStockAsync(pharmacyId, productId, ct);

        if (!wasAvailable && stock!.Available > 0)
            await events.PublishAsync(new ProductBackInStockEvent(
                productId, stock.Product?.Name ?? string.Empty, pharmacyId, pharmacy.Name, stock.Available), ct);

        return new PharmacyStockItemDto(
            stock!.ProductId, stock.Product?.Name ?? string.Empty, stock.Product?.Manufacturer?.Name ?? string.Empty,
            stock.Product?.RequiresPrescription ?? false, stock.Quantity, stock.Reserved, stock.Available, stock.IsLow);
    }

    private async Task<PharmacyStore> EnsurePharmacyAsync(int id, CancellationToken ct) =>
        await repository.GetPharmacyAsync(id, ct) ?? throw new NotFoundException("Аптеку не знайдено.");

    private static void Apply(PharmacyStore pharmacy, SavePharmacyCommand c)
    {
        pharmacy.Name = c.Name.Trim();
        pharmacy.City = c.City.Trim();
        pharmacy.Address = c.Address.Trim();
        pharmacy.Phone = c.Phone.Trim();
        pharmacy.OpeningHours = c.OpeningHours.Trim();
        pharmacy.Latitude = c.Latitude;
        pharmacy.Longitude = c.Longitude;
    }
}
