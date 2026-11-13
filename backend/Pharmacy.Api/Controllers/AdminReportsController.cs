using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pharmacy.Api.Infrastructure;
using Pharmacy.Application.Reports;

namespace Pharmacy.Api.Controllers;

public class ReportQuery
{
    public DateTime? From { get; init; }
    public DateTime? To { get; init; }

    [Range(1, 100)]
    public int Limit { get; init; } = 10;

    public ReportRequest ToRequest() => new(From?.ToUniversalTime(), To?.ToUniversalTime(), Limit);
}

[ApiController]
[Route("api/admin/reports")]
[Authorize(Policy = AuthPolicies.Admin)]
public class AdminReportsController(IReportService reports) : ControllerBase
{
    [HttpGet]
    public ActionResult<IReadOnlyList<ReportInfo>> List() => Ok(reports.GetAvailable());

    [HttpGet("{code}")]
    public async Task<ActionResult<ReportResult>> Generate(string code, [FromQuery] ReportQuery query, CancellationToken ct) =>
        Ok(await reports.GenerateAsync(code, query.ToRequest(), ct));

    [HttpGet("{code}/csv")]
    public async Task<IActionResult> Csv(string code, [FromQuery] ReportQuery query, CancellationToken ct)
    {
        var report = await reports.GenerateAsync(code, query.ToRequest(), ct);
        return File(ReportCsvWriter.Write(report), "text/csv; charset=utf-8", $"{report.Code}-{report.GeneratedAt:yyyyMMdd-HHmm}.csv");
    }
}
