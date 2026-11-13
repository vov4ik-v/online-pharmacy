namespace Pharmacy.Application.Reports;

public enum ReportColumnKind
{
    Text,
    Number,
    Money,
    Percent,
    Date
}

public record ReportColumn(string Key, string Title, ReportColumnKind Kind = ReportColumnKind.Text);

public record ReportSummaryItem(string Label, decimal Value, ReportColumnKind Kind = ReportColumnKind.Number);

public record ReportRequest(DateTime? FromUtc, DateTime? ToUtc, int Limit = 10);

public record ReportInfo(string Code, string Title, string Description, bool UsesPeriod);

public record ReportResult(
    string Code,
    string Title,
    string? Subtitle,
    IReadOnlyList<ReportColumn> Columns,
    IReadOnlyList<IReadOnlyList<object?>> Rows,
    IReadOnlyList<ReportSummaryItem> Summary,
    DateTime GeneratedAt);
