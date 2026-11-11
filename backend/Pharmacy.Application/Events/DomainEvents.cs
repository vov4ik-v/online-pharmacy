using Pharmacy.Domain.Orders;

namespace Pharmacy.Application.Events;

public interface IDomainEvent
{
    DateTime OccurredAt { get; }
}

public record OrderStatusChangedEvent(
    int OrderId,
    string OrderNumber,
    int CustomerId,
    OrderStatus? From,
    OrderStatus To,
    DeliveryMethod DeliveryMethod,
    string? Comment) : IDomainEvent
{
    public DateTime OccurredAt { get; } = DateTime.UtcNow;
}

public record ProductBackInStockEvent(
    int ProductId,
    string ProductName,
    int PharmacyId,
    string PharmacyName,
    int Available) : IDomainEvent
{
    public DateTime OccurredAt { get; } = DateTime.UtcNow;
}

public record BonusAccruedEvent(
    int UserId,
    decimal Amount,
    decimal Balance,
    string Reason,
    int? OrderId) : IDomainEvent
{
    public DateTime OccurredAt { get; } = DateTime.UtcNow;
}

public record PromotionStartedEvent(
    int PromotionId,
    string Title,
    string? Description,
    decimal DiscountPercent,
    DateTime EndsAt) : IDomainEvent
{
    public DateTime OccurredAt { get; } = DateTime.UtcNow;
}
