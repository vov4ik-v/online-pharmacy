using Pharmacy.Domain.Pharmacies;

namespace Pharmacy.Application.Inventory;

public interface IStockRepository
{
    Task<IReadOnlyList<Stock>> GetForProductsAsync(IReadOnlyCollection<int> productIds, int? pharmacyId, CancellationToken ct = default);
}
