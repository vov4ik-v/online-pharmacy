using Pharmacy.Domain.Common;

namespace Pharmacy.Domain.Promotions;

public class Promotion : Entity
{
    private Promotion()
    {
    }

    public string Title { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public decimal DiscountPercent { get; private set; }
    public int? ProductId { get; private set; }
    public int? CategoryId { get; private set; }
    public DateTime StartsAt { get; private set; }
    public DateTime EndsAt { get; private set; }
    public bool IsEnabled { get; private set; }

    public static Promotion Create(
        string title,
        string? description,
        decimal discountPercent,
        int? productId,
        int? categoryId,
        DateTime startsAt,
        DateTime endsAt)
    {
        var promotion = new Promotion { IsEnabled = true };
        promotion.Update(title, description, discountPercent, productId, categoryId, startsAt, endsAt);
        return promotion;
    }

    public void Update(
        string title,
        string? description,
        decimal discountPercent,
        int? productId,
        int? categoryId,
        DateTime startsAt,
        DateTime endsAt)
    {
        if (string.IsNullOrWhiteSpace(title)) throw new DomainException("Вкажіть назву акції.");
        if (discountPercent is <= 0 or > 90) throw new DomainException("Знижка акції має бути від 1 до 90%.");
        if (productId is not null && categoryId is not null)
            throw new DomainException("Акція діє або на товар, або на категорію, але не на обидва одночасно.");
        if (endsAt <= startsAt) throw new DomainException("Дата завершення акції має бути пізніше за дату початку.");

        Title = title.Trim();
        Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
        DiscountPercent = discountPercent;
        ProductId = productId;
        CategoryId = categoryId;
        StartsAt = startsAt;
        EndsAt = endsAt;
    }

    public void SetEnabled(bool enabled) => IsEnabled = enabled;

    public bool IsActiveAt(DateTime moment) => IsEnabled && moment >= StartsAt && moment < EndsAt;
}
