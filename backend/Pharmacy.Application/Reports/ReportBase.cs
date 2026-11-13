using System.Globalization;
using Pharmacy.Application.Common.Exceptions;

namespace Pharmacy.Application.Reports;

public interface IReport
{
    ReportInfo Info { get; }
    Task<ReportResult> GenerateAsync(ReportRequest request, CancellationToken ct = default);
}

public abstract class ReportBase<TRow>(TimeProvider clock) : IReport
{
    protected const int MaxPeriodDays = 366;
    private static readonly CultureInfo Ukrainian = CultureInfo.GetCultureInfo("uk-UA");

    public abstract ReportInfo Info { get; }

    protected abstract IReadOnlyList<ReportColumn> Columns { get; }

    public async Task<ReportResult> GenerateAsync(ReportRequest request, CancellationToken ct = default)
    {
        var normalized = Normalize(request);
        Validate(normalized);

        var data = await LoadAsync(normalized, ct);
        var rows = Order(Transform(data, normalized)).ToList();
        var summary = Summarize(rows, normalized);

        return new ReportResult(
            Info.Code,
            Info.Title,
            Describe(normalized),
            Columns,
            rows.Select(ToCells).ToList(),
            summary,
            clock.GetUtcNow().UtcDateTime);
    }

    protected abstract Task<IReadOnlyList<TRow>> LoadAsync(ReportRequest request, CancellationToken ct);

    protected abstract IReadOnlyList<object?> ToCells(TRow row);

    protected virtual IEnumerable<TRow> Transform(IReadOnlyList<TRow> rows, ReportRequest request) => rows;

    protected virtual IEnumerable<TRow> Order(IEnumerable<TRow> rows) => rows;

    protected virtual IReadOnlyList<ReportSummaryItem> Summarize(IReadOnlyList<TRow> rows, ReportRequest request) => [];

    protected virtual ReportRequest Normalize(ReportRequest request)
    {
        if (!Info.UsesPeriod) return request with { FromUtc = null, ToUtc = null };
        var to = request.ToUtc ?? clock.GetUtcNow().UtcDateTime;
        var from = request.FromUtc ?? to.AddDays(-30);
        return request with { FromUtc = from, ToUtc = to, Limit = Math.Clamp(request.Limit, 1, 100) };
    }

    protected virtual void Validate(ReportRequest request)
    {
        if (!Info.UsesPeriod) return;
        if (request.FromUtc >= request.ToUtc)
            throw new BusinessRuleException("Початок періоду має бути раніше за кінець.");
        if ((request.ToUtc!.Value - request.FromUtc!.Value).TotalDays > MaxPeriodDays)
            throw new BusinessRuleException($"Період звіту не може перевищувати {MaxPeriodDays} днів.");
    }

    protected virtual string? Describe(ReportRequest request) =>
        Info.UsesPeriod
            ? $"Період: {request.FromUtc!.Value.ToString("d MMMM yyyy", Ukrainian)} — {request.ToUtc!.Value.AddTicks(-1).ToString("d MMMM yyyy", Ukrainian)}"
            : null;
}
