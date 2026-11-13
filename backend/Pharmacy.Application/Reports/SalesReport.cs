namespace Pharmacy.Application.Reports;

public class SalesReport(IReportDataSource data, TimeProvider clock) : ReportBase<DailySalesRow>(clock)
{
    public override ReportInfo Info { get; } =
        new("sales", "Продажі по днях", "Кількість замовлень, виручка та знижки за кожен день періоду (без скасованих).", true);

    protected override IReadOnlyList<ReportColumn> Columns { get; } =
    [
        new("day", "Дата", ReportColumnKind.Date),
        new("orders", "Замовлень", ReportColumnKind.Number),
        new("items", "Товарів, шт.", ReportColumnKind.Number),
        new("subtotal", "Сума без знижок", ReportColumnKind.Money),
        new("discount", "Знижки", ReportColumnKind.Money),
        new("bonuses", "Оплачено бонусами", ReportColumnKind.Money),
        new("revenue", "Виручка", ReportColumnKind.Money)
    ];

    protected override Task<IReadOnlyList<DailySalesRow>> LoadAsync(ReportRequest request, CancellationToken ct) =>
        data.GetDailySalesAsync(request.FromUtc!.Value, request.ToUtc!.Value, ct);

    protected override IEnumerable<DailySalesRow> Order(IEnumerable<DailySalesRow> rows) => rows.OrderBy(r => r.Day);

    protected override IReadOnlyList<object?> ToCells(DailySalesRow r) =>
        [r.Day.ToString("yyyy-MM-dd"), r.Orders, r.Items, r.Subtotal, r.Discount, r.BonusesRedeemed, r.Revenue];

    protected override IReadOnlyList<ReportSummaryItem> Summarize(IReadOnlyList<DailySalesRow> rows, ReportRequest request)
    {
        var orders = rows.Sum(r => r.Orders);
        var revenue = rows.Sum(r => r.Revenue);
        return
        [
            new("Замовлень", orders),
            new("Виручка", revenue, ReportColumnKind.Money),
            new("Середній чек", orders == 0 ? 0 : Math.Round(revenue / orders, 2), ReportColumnKind.Money),
            new("Знижки", rows.Sum(r => r.Discount), ReportColumnKind.Money),
            new("Оплачено бонусами", rows.Sum(r => r.BonusesRedeemed), ReportColumnKind.Money)
        ];
    }
}
