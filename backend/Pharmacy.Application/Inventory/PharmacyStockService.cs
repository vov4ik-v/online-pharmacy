using Pharmacy.Application.Common;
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
}

public class PharmacyStockService(IStockRepository stocks) : IPharmacyStockService
{
    public async Task<PagedResult<PharmacyStockItemDto>> SearchAsync(PharmacyStockFilter filter, CancellationToken ct = default)
    {
        var result = await stocks.SearchAsync(filter, ct);
        return new PagedResult<PharmacyStockItemDto>(
            result.Items.Select(StockMapper.ToDto).ToList(), result.Page, result.PageSize, result.TotalCount);
    }
}

public static class StockMapper
{
    public static PharmacyStockItemDto ToDto(Stock stock) => new(
        stock.ProductId,
        stock.Product?.Name ?? string.Empty,
        stock.Product?.Manufacturer?.Name ?? string.Empty,
        stock.Product?.RequiresPrescription ?? false,
        stock.Quantity,
        stock.Reserved,
        stock.Available,
        stock.IsLow);
}
