namespace Pharmacy.Application.Pricing;

public record ActivePromotion(
    int Id,
    string Title,
    string? Description,
    decimal DiscountPercent,
    int? ProductId,
    IReadOnlySet<int>? CategoryIds,
    DateTime EndsAt)
{
    public bool AppliesTo(int productId, int categoryId) =>
        ProductId is { } p ? p == productId
        : CategoryIds is { } c ? c.Contains(categoryId)
        : true;
}
