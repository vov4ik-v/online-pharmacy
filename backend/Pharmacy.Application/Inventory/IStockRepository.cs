using Pharmacy.Application.Common;
using Pharmacy.Domain.Pharmacies;

namespace Pharmacy.Application.Inventory;

public record PharmacyStockFilter(int PharmacyId, string? Search, bool LowOnly, int Page, int PageSize);

public interface IStockRepository
{
    Task<IReadOnlyList<Stock>> GetForProductsAsync(IReadOnlyCollection<int> productIds, int? pharmacyId, CancellationToken ct = default);
    Task<PagedResult<Stock>> SearchAsync(PharmacyStockFilter filter, CancellationToken ct = default);
    Task<Stock?> GetAsync(int pharmacyId, int productId, CancellationToken ct = default);
}
