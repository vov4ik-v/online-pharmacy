using Pharmacy.Application.Common;
using Pharmacy.Application.Common.Exceptions;
using Pharmacy.Application.Inventory;
using Pharmacy.Application.Loyalty;
using Pharmacy.Application.Payments;
using Pharmacy.Application.Pharmacies;
using Pharmacy.Domain.Orders;

namespace Pharmacy.Application.Orders;

public interface IOrderLifecycleService
{
    Task<OrderDto> CancelByCustomerAsync(int userId, int orderId, string reason, CancellationToken ct = default);
    Task<OrderDto> ApplyStaffActionAsync(StaffActor actor, int orderId, OrderAction action, string? comment, CancellationToken ct = default);
}

public class OrderLifecycleService(
    IOrderRepository orders,
    IInventoryService inventory,
    ILoyaltyRepository loyaltyCards,
    IPaymentGateway paymentGateway,
    IPharmacyRepository pharmacies,
    IUnitOfWork unitOfWork) : IOrderLifecycleService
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
        return await TransitionAsync(order, () => order.Apply(action, actor.UserId, comment), ct);
    }

    private async Task<OrderDto> TransitionAsync(Order order, Action transition, CancellationToken ct)
    {
        await using var transaction = await unitOfWork.BeginTransactionAsync(ct);

        var from = order.Status;
        transition();
        await inventory.ApplyTransitionAsync(order, from, ct);

        if (order.Status == OrderStatus.Cancelled)
            await CompensateAsync(order, ct);

        await unitOfWork.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);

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
