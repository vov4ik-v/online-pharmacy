namespace Pharmacy.Application.Reports;

public class TopProductsReport(IReportDataSource data, TimeProvider clock) : ReportBase<ProductSalesRow>(clock)
{
    public override ReportInfo Info { get; } =
        new("top-products", "Найпопулярніші товари", "Товари з найбільшою кількістю продажів за період.", true);

    protected override IReadOnlyList<ReportColumn> Columns { get; } =
    [
        new("rank", "№", ReportColumnKind.Number),
        new("product", "Товар"),
        new("category", "Категорія"),
        new("quantity", "Продано, шт.", ReportColumnKind.Number),
        new("revenue", "Виручка", ReportColumnKind.Money),
        new("share", "Частка виручки", ReportColumnKind.Percent)
    ];

    private decimal _totalRevenue;
    private int _rank;

    protected override Task<IReadOnlyList<ProductSalesRow>> LoadAsync(ReportRequest request, CancellationToken ct) =>
        data.GetProductSalesAsync(request.FromUtc!.Value, request.ToUtc!.Value, ct);

    protected override IEnumerable<ProductSalesRow> Transform(IReadOnlyList<ProductSalesRow> rows, ReportRequest request)
    {
        _totalRevenue = rows.Sum(r => r.Revenue);
        _rank = 0;
        return rows.OrderByDescending(r => r.Quantity).ThenByDescending(r => r.Revenue).Take(request.Limit);
    }

    protected override IReadOnlyList<object?> ToCells(ProductSalesRow r) =>
        [++_rank, r.ProductName, r.CategoryName, r.Quantity, r.Revenue,
            _totalRevenue == 0 ? 0m : Math.Round(r.Revenue / _totalRevenue, 4)];

    protected override IReadOnlyList<ReportSummaryItem> Summarize(IReadOnlyList<ProductSalesRow> rows, ReportRequest request) =>
    [
        new("Позицій у звіті", rows.Count),
        new("Продано цих товарів, шт.", rows.Sum(r => r.Quantity)),
        new("Їхня виручка", rows.Sum(r => r.Revenue), ReportColumnKind.Money)
    ];
}
