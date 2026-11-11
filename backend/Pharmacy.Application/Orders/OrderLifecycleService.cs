using Pharmacy.Application.Common;
using Pharmacy.Application.Common.Exceptions;
using Pharmacy.Application.Events;
using Pharmacy.Application.Inventory;
using Pharmacy.Application.Loyalty;
using Pharmacy.Application.Payments;
using Pharmacy.Application.Pharmacies;
using Pharmacy.Domain.Orders;
using Pharmacy.Domain.Prescriptions;

namespace Pharmacy.Application.Orders;

public interface IOrderLifecycleService
{
    Task<OrderDto> CancelByCustomerAsync(int userId, int orderId, string reason, CancellationToken ct = default);
    Task<OrderDto> ApplyStaffActionAsync(StaffActor actor, int orderId, OrderAction action, string? comment, CancellationToken ct = default);
    Task<OrderDto> ReviewPrescriptionAsync(StaffActor actor, int orderId, bool approve, string? comment, CancellationToken ct = default);
}

public class OrderLifecycleService(
    IOrderRepository orders,
    IInventoryService inventory,
    ILoyaltyRepository loyaltyCards,
    IPaymentGateway paymentGateway,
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

    public async Task<OrderDto> ApplyStaffActionAsync(
        StaffActor actor, int orderId, OrderAction action, string? comment, CancellationToken ct = default)
    {
        var order = await orders.GetByIdAsync(orderId, ct)
            ?? throw new NotFoundException("Замовлення не знайдено.");
        OrderAccessPolicy.EnsureCanManage(actor, order);

        if (action == OrderAction.Confirm && order.RequiresPrescription &&
            order.Prescription?.Status != PrescriptionStatus.Approved)
            throw new BusinessRuleException("Спершу перевірте й підтвердьте рецепт до цього замовлення.");

        return await TransitionAsync(order, () => order.Apply(action, actor.UserId, comment), ct);
    }

    public async Task<OrderDto> ReviewPrescriptionAsync(
        StaffActor actor, int orderId, bool approve, string? comment, CancellationToken ct = default)
    {
        var order = await orders.GetByIdAsync(orderId, ct)
            ?? throw new NotFoundException("Замовлення не знайдено.");
        OrderAccessPolicy.EnsureCanManage(actor, order);

        var prescription = order.Prescription ?? throw new BusinessRuleException("До замовлення не додано рецепт.");
        if (order.State.IsFinal) throw new BusinessRuleException("Замовлення вже закрите.");

        if (approve) prescription.Approve();
        else prescription.Reject(comment ?? string.Empty);

        await unitOfWork.SaveChangesAsync(ct);
        var pharmacy = order.Delivery.PharmacyId is { } id ? await pharmacies.GetByIdAsync(id, ct) : null;
        return OrderMapper.ToDto(order, pharmacy);
    }

    private async Task<OrderDto> TransitionAsync(Order order, Action transition, CancellationToken ct)
    {
        await using var transaction = await unitOfWork.BeginTransactionAsync(ct);

        var from = order.Status;
        transition();
        await inventory.ApplyTransitionAsync(order, from, ct);

        if (order.Status == OrderStatus.Cancelled)
            await CompensateAsync(order, ct);

        if (order.Status is OrderStatus.Completed or OrderStatus.Delivered &&
            order.Payment is { Method: PaymentMethod.CashOnDelivery, Status: PaymentStatus.Pending } cash)
            cash.MarkPaid($"CASH-{order.Number}");

        await unitOfWork.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);

        await events.PublishAsync(new OrderStatusChangedEvent(
            order.Id, order.Number, order.UserId, from, order.Status, order.Delivery.Method,
            order.Status == OrderStatus.Cancelled ? order.CancellationReason : null), ct);

        var pharmacy = order.Delivery.PharmacyId is { } id ? await pharmacies.GetByIdAsync(id, ct) : null;
        return OrderMapper.ToDto(order, pharmacy);
    }

    private async Task CompensateAsync(Order order, CancellationToken ct)
    {
        if (order.BonusesRedeemed > 0)
        {
            var card = await loyaltyCards.GetByUserIdAsync(order.UserId, ct: ct);
            card?.Accrue(order.BonusesRedeemed, $"Повернення бонусів за скасоване замовлення {order.Number}", order.Id);
        }

        if (order.Payment is { Status: PaymentStatus.Paid, TransactionId: { } transactionId } payment)
        {
            var refund = await paymentGateway.RefundAsync(transactionId, payment.Amount, ct);
            if (!refund.Succeeded)
                throw new BusinessRuleException($"Не вдалося повернути кошти: {refund.Error}");
            payment.MarkRefunded();
        }
    }
}
