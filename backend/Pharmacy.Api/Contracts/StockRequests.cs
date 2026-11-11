using System.ComponentModel.DataAnnotations;
using Pharmacy.Application.Inventory;

namespace Pharmacy.Api.Contracts;

public class PharmacyStockSearchRequest
{
    [StringLength(100)]
    public string? Search { get; init; }

    public bool LowOnly { get; init; }

    [Range(1, 10000)]
    public int Page { get; init; } = 1;

    [Range(1, 100)]
    public int PageSize { get; init; } = 25;

    public PharmacyStockFilter ToFilter(int pharmacyId) =>
        new(pharmacyId, string.IsNullOrWhiteSpace(Search) ? null : Search.Trim(), LowOnly, Page, PageSize);
}

public class SetStockQuantityRequest
{
    [Range(0, 100000)]
    public int Quantity { get; init; }
}
