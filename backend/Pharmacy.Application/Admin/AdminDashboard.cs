using Pharmacy.Domain.Orders;

namespace Pharmacy.Application.Admin;

public record StatusCountDto(OrderStatus Status, int Count);

public record AdminDashboardDto(
    int Products,
    int Pharmacies,
    int Customers,
    int Pharmacists,
    int OrdersToday,
    decimal RevenueToday,
    decimal RevenueMonth,
    int PendingPrescriptions,
    int LowStockPositions,
    int ActivePromotions,
    IReadOnlyList<StatusCountDto> OrdersByStatus);

public interface IAdminDashboardQuery
{
    Task<AdminDashboardDto> GetAsync(DateTime dayStartUtc, DateTime monthStartUtc, DateTime nowUtc, CancellationToken ct = default);
}

public interface IAdminDashboardService
{
    Task<AdminDashboardDto> GetAsync(CancellationToken ct = default);
}

public class AdminDashboardService(IAdminDashboardQuery query, TimeProvider clock) : IAdminDashboardService
{
    public Task<AdminDashboardDto> GetAsync(CancellationToken ct = default)
    {
        var now = clock.GetUtcNow().UtcDateTime;
        var kyiv = TimeZoneInfo.TryFindSystemTimeZoneById("Europe/Kyiv", out var tz) ? tz : TimeZoneInfo.Utc;
        var local = TimeZoneInfo.ConvertTimeFromUtc(now, kyiv);
        var dayStart = TimeZoneInfo.ConvertTimeToUtc(local.Date, kyiv);
        var monthStart = TimeZoneInfo.ConvertTimeToUtc(new DateTime(local.Year, local.Month, 1), kyiv);
        return query.GetAsync(dayStart, monthStart, now, ct);
    }
}
