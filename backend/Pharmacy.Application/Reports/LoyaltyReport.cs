using Pharmacy.Application.Loyalty.Factories;

namespace Pharmacy.Application.Reports;

public class LoyaltyReport(IReportDataSource data, ILoyaltyPolicyFactoryProvider factories, TimeProvider clock)
    : ReportBase<LoyaltyCategoryRow>(clock)
{
    public override ReportInfo Info { get; } =
        new("loyalty", "Програма лояльності", "Покупки, нараховані та списані бонуси за категоріями клієнтів.", true);

    protected override IReadOnlyList<ReportColumn> Columns { get; } =
    [
        new("category", "Категорія"),
        new("customers", "Клієнтів", ReportColumnKind.Number),
        new("orders", "Замовлень", ReportColumnKind.Number),
        new("revenue", "Виручка", ReportColumnKind.Money),
        new("accrued", "Нараховано бонусів", ReportColumnKind.Money),
        new("redeemed", "Списано бонусів", ReportColumnKind.Money)
    ];

    protected override Task<IReadOnlyList<LoyaltyCategoryRow>> LoadAsync(ReportRequest request, CancellationToken ct) =>
        data.GetLoyaltyAsync(request.FromUtc!.Value, request.ToUtc!.Value, ct);

    protected override IEnumerable<LoyaltyCategoryRow> Order(IEnumerable<LoyaltyCategoryRow> rows) => rows.OrderBy(r => r.Category);

    protected override IReadOnlyList<object?> ToCells(LoyaltyCategoryRow r) =>
        [factories.GetFactory(r.Category).DisplayName, r.Customers, r.Orders, r.Revenue, r.BonusesAccrued, r.BonusesRedeemed];

    protected override IReadOnlyList<ReportSummaryItem> Summarize(IReadOnlyList<LoyaltyCategoryRow> rows, ReportRequest request) =>
    [
        new("Клієнтів", rows.Sum(r => r.Customers)),
        new("Нараховано бонусів", rows.Sum(r => r.BonusesAccrued), ReportColumnKind.Money),
        new("Списано бонусів", rows.Sum(r => r.BonusesRedeemed), ReportColumnKind.Money)
    ];
}
