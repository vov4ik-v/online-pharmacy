using Pharmacy.Domain.Loyalty;

namespace Pharmacy.Application.Reports;

public record DailySalesRow(DateOnly Day, int Orders, int Items, decimal Subtotal, decimal Discount, decimal BonusesRedeemed, decimal Revenue);

public record ProductSalesRow(int ProductId, string ProductName, string CategoryName, int Quantity, decimal Revenue);

public record LowStockRow(string PharmacyName, string ProductName, int Quantity, int Reserved, int Available);

public record LoyaltyCategoryRow(CustomerCategory Category, int Customers, int Orders, decimal Revenue, decimal BonusesAccrued, decimal BonusesRedeemed);

public interface IReportDataSource
{
    Task<IReadOnlyList<DailySalesRow>> GetDailySalesAsync(DateTime fromUtc, DateTime toUtc, CancellationToken ct = default);
    Task<IReadOnlyList<ProductSalesRow>> GetProductSalesAsync(DateTime fromUtc, DateTime toUtc, CancellationToken ct = default);
    Task<IReadOnlyList<LowStockRow>> GetLowStockAsync(int threshold, CancellationToken ct = default);
    Task<IReadOnlyList<LoyaltyCategoryRow>> GetLoyaltyAsync(DateTime fromUtc, DateTime toUtc, CancellationToken ct = default);
}
