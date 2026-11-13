using Pharmacy.Domain.Pharmacies;

namespace Pharmacy.Application.Reports;

public class LowStockReport(IReportDataSource data, TimeProvider clock) : ReportBase<LowStockRow>(clock)
{
    public override ReportInfo Info { get; } =
        new("low-stock", "Залишки, що закінчуються", $"Позиції з доступним залишком {Stock.LowStockThreshold} шт. і менше в усіх аптеках.", false);

    protected override IReadOnlyList<ReportColumn> Columns { get; } =
    [
        new("pharmacy", "Аптека"),
        new("product", "Товар"),
        new("quantity", "Усього", ReportColumnKind.Number),
        new("reserved", "Заброньовано", ReportColumnKind.Number),
        new("available", "Доступно", ReportColumnKind.Number)
    ];

    protected override Task<IReadOnlyList<LowStockRow>> LoadAsync(ReportRequest request, CancellationToken ct) =>
        data.GetLowStockAsync(Stock.LowStockThreshold, ct);

    protected override IEnumerable<LowStockRow> Order(IEnumerable<LowStockRow> rows) =>
        rows.OrderBy(r => r.Available).ThenBy(r => r.PharmacyName).ThenBy(r => r.ProductName);

    protected override IReadOnlyList<object?> ToCells(LowStockRow r) => [r.PharmacyName, r.ProductName, r.Quantity, r.Reserved, r.Available];

    protected override IReadOnlyList<ReportSummaryItem> Summarize(IReadOnlyList<LowStockRow> rows, ReportRequest request) =>
    [
        new("Позицій", rows.Count),
        new("Немає в наявності", rows.Count(r => r.Available <= 0)),
        new("Аптек зачеплено", rows.Select(r => r.PharmacyName).Distinct().Count())
    ];

    protected override string? Describe(ReportRequest request) => $"Поріг: {Stock.LowStockThreshold} шт. Стан на зараз.";
}
