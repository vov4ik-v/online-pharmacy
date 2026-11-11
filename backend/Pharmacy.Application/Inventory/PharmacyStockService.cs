using Pharmacy.Application.Common;
using Pharmacy.Application.Common.Exceptions;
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

public class PharmacyStockService(IStockRepository stocks, IUnitOfWork unitOfWork) : IPharmacyStockService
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
        stock.SetQuantity(quantity);
        await unitOfWork.SaveChangesAsync(ct);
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
