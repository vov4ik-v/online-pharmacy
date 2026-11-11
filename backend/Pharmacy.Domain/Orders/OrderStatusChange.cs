using Pharmacy.Domain.Common;

namespace Pharmacy.Domain.Orders;

public class OrderStatusChange : Entity
{
    private OrderStatusChange()
    {
    }

    internal OrderStatusChange(OrderStatus? from, OrderStatus to, int? changedByUserId, string? comment)
    {
        FromStatus = from;
        ToStatus = to;
        ChangedByUserId = changedByUserId;
        Comment = string.IsNullOrWhiteSpace(comment) ? null : comment.Trim();
        ChangedAt = DateTime.UtcNow;
    }

    public int OrderId { get; private set; }
    public OrderStatus? FromStatus { get; private set; }
    public OrderStatus ToStatus { get; private set; }
    public int? ChangedByUserId { get; private set; }
    public string? Comment { get; private set; }
    public DateTime ChangedAt { get; private set; }
}
