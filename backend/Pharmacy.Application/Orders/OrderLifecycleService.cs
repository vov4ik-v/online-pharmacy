using Pharmacy.Application.Common;
using Pharmacy.Application.Common.Exceptions;
using Pharmacy.Application.Events;
using Pharmacy.Application.Inventory;
using Pharmacy.Application.Pharmacies;
using Pharmacy.Domain.Orders;

namespace Pharmacy.Application.Orders;

public interface IOrderLifecycleService
{
    Task<OrderDto> CancelByCustomerAsync(int userId, int orderId, string reason, CancellationToken ct = default);
    Task<OrderDto> ApplyActionAsync(int adminUserId, int orderId, OrderAction action, string? comment, CancellationToken ct = default);
}

public class OrderLifecycleService(
    IOrderRepository orders,
    IInventoryService inventory,
    IPharmacyRepository pharmacies,
    IUnitOfWork unitOfWork,
    IDomainEventPublisher events) : IOrderLifecycleService
{
    public async Task<OrderDto> CancelByCustomerAsync(int userId, int orderId, string reason, CancellationToken ct = default)
    {
        var order = await orders.GetForCustomerAsync(orderId, userId, ct)
            ?? throw new NotFoundException("Замовлення не знайдено.");
        return await TransitionAsync(order, () => order.Cancel(userId, reason, byCustomer: true), ct);
    }

    public async Task<OrderDto> ApplyActionAsync(
        int adminUserId, int orderId, OrderAction action, string? comment, CancellationToken ct = default)
    {
        var order = await orders.GetByIdAsync(orderId, ct)
            ?? throw new NotFoundException("Замовлення не знайдено.");

        return await TransitionAsync(order, () => order.Apply(action, adminUserId, comment), ct);
    }

    private async Task<OrderDto> TransitionAsync(Order order, Action transition, CancellationToken ct)
    {
        await using var transaction = await unitOfWork.BeginTransactionAsync(ct);

        var from = order.Status;
        transition();
        await inventory.ApplyTransitionAsync(order, from, ct);

        if (order.Payment is { Status: PaymentStatus.Pending } payment)
        {
            if (order.Status is OrderStatus.Completed or OrderStatus.Delivered) payment.MarkPaid();
            else if (order.Status == OrderStatus.Cancelled) payment.Cancel();
        }

        await unitOfWork.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);

        await events.PublishAsync(new OrderStatusChangedEvent(
            order.Id, order.Number, order.UserId, from, order.Status, order.Delivery.Method,
            order.Status == OrderStatus.Cancelled ? order.CancellationReason : null), ct);

        var pharmacy = order.Delivery.PharmacyId is { } id ? await pharmacies.GetByIdAsync(id, ct) : null;
        return OrderMapper.ToDto(order, pharmacy);
    }
}
