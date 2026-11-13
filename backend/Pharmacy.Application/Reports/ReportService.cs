using Pharmacy.Application.Common.Exceptions;

namespace Pharmacy.Application.Reports;

public interface IReportService
{
    IReadOnlyList<ReportInfo> GetAvailable();
    Task<ReportResult> GenerateAsync(string code, ReportRequest request, CancellationToken ct = default);
}

public class ReportService(IEnumerable<IReport> reports) : IReportService
{
    private readonly IReadOnlyDictionary<string, IReport> _reports =
        reports.ToDictionary(r => r.Info.Code, StringComparer.OrdinalIgnoreCase);

    public IReadOnlyList<ReportInfo> GetAvailable() => _reports.Values.Select(r => r.Info).ToList();

    public Task<ReportResult> GenerateAsync(string code, ReportRequest request, CancellationToken ct = default) =>
        _reports.TryGetValue(code, out var report)
            ? report.GenerateAsync(request, ct)
            : throw new NotFoundException($"Звіт «{code}» не знайдено.");
}
