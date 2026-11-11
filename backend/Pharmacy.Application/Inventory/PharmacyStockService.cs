using Pharmacy.Application.Common;
using Pharmacy.Application.Common.Exceptions;
using Pharmacy.Application.Events;
using Pharmacy.Domain.Pharmacies;

namespace Pharmacy.Application.Inventory;

public record PharmacyStockItemDto(
    int ProductId,
    string ProductName,
    string ManufacturerName,
    bool RequiresPrescription,
    int Quantity,
    int Reserved,
    int Available,
    bool IsLow);

public interface IPharmacyStockService
{
    Task<PagedResult<PharmacyStockItemDto>> SearchAsync(PharmacyStockFilter filter, CancellationToken ct = default);
    Task<PharmacyStockItemDto> SetQuantityAsync(int pharmacyId, int productId, int quantity, CancellationToken ct = default);
}

public class PharmacyStockService(IStockRepository stocks, IUnitOfWork unitOfWork, IDomainEventPublisher events)
    : IPharmacyStockService
{
    public async Task<PagedResult<PharmacyStockItemDto>> SearchAsync(PharmacyStockFilter filter, CancellationToken ct = default)
    {
        var result = await stocks.SearchAsync(filter, ct);
        return new PagedResult<PharmacyStockItemDto>(
            result.Items.Select(ToDto).ToList(), result.Page, result.PageSize, result.TotalCount);
    }

    public async Task<PharmacyStockItemDto> SetQuantityAsync(int pharmacyId, int productId, int quantity, CancellationToken ct = default)
    {
        var stock = await stocks.GetAsync(pharmacyId, productId, ct)
            ?? throw new NotFoundException("Цього товару немає в асортименті аптеки.");
        var wasAvailable = stock.Available > 0;
        stock.SetQuantity(quantity);
        await unitOfWork.SaveChangesAsync(ct);

        if (!wasAvailable && stock.Available > 0)
            await events.PublishAsync(new ProductBackInStockEvent(
                stock.ProductId, stock.Product?.Name ?? string.Empty,
                stock.PharmacyId, stock.Pharmacy?.Name ?? string.Empty, stock.Available), ct);

        return ToDto(stock);
    }

    private static PharmacyStockItemDto ToDto(Stock stock) => new(
        stock.ProductId,
        stock.Product?.Name ?? string.Empty,
        stock.Product?.Manufacturer?.Name ?? string.Empty,
        stock.Product?.RequiresPrescription ?? false,
        stock.Quantity,
        stock.Reserved,
        stock.Available,
        stock.IsLow);
}
