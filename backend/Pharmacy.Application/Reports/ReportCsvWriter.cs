using System.Globalization;
using System.Text;

namespace Pharmacy.Application.Reports;

public static class ReportCsvWriter
{
    private const char Separator = ';';

    public static byte[] Write(ReportResult report)
    {
        var sb = new StringBuilder();
        sb.AppendLine(Escape(report.Title));
        if (report.Subtitle is { } subtitle) sb.AppendLine(Escape(subtitle));
        sb.AppendLine();
        sb.AppendLine(string.Join(Separator, report.Columns.Select(c => Escape(c.Title))));
        foreach (var row in report.Rows)
            sb.AppendLine(string.Join(Separator, row.Select((value, i) => Escape(Format(value, report.Columns[i].Kind)))));
        sb.AppendLine();
        foreach (var item in report.Summary)
            sb.AppendLine($"{Escape(item.Label)}{Separator}{Escape(Format(item.Value, item.Kind))}");

        return Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray();
    }

    private static string Format(object? value, ReportColumnKind kind) => value switch
    {
        null => string.Empty,
        decimal d when kind == ReportColumnKind.Percent => (d * 100).ToString("0.##", CultureInfo.InvariantCulture) + "%",
        decimal d => d.ToString("0.00", CultureInfo.InvariantCulture),
        IFormattable f => f.ToString(null, CultureInfo.InvariantCulture),
        _ => value.ToString() ?? string.Empty
    };

    private static string Escape(string value) =>
        value.IndexOfAny([Separator, '"', '\n', '\r']) >= 0 ? $"\"{value.Replace("\"", "\"\"")}\"" : value;
}
