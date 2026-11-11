using Pharmacy.Application.Carts;
using Pharmacy.Application.Common;
using Pharmacy.Application.Common.Exceptions;
using Pharmacy.Application.Events;
using Pharmacy.Application.Inventory;
using Pharmacy.Application.Loyalty;
using Pharmacy.Application.Loyalty.Factories;
using Pharmacy.Application.Orders.Delivery;
using Pharmacy.Application.Orders.Validation;
using Pharmacy.Application.Payments;
using Pharmacy.Application.Pharmacies;
using Pharmacy.Application.Prescriptions;
using Pharmacy.Application.Pricing;
using Pharmacy.Domain.Carts;
using Pharmacy.Domain.Common;
using Pharmacy.Domain.Loyalty;
using Pharmacy.Domain.Orders;
using Pharmacy.Domain.Prescriptions;

namespace Pharmacy.Application.Orders.Checkout;

public class CheckoutFacade(
    ICartRepository carts,
    ILoyaltyRepository loyaltyCards,
    IPrescriptionRepository prescriptions,
    IPharmacyRepository pharmacies,
    IOrderRepository orders,
    IPricingService pricing,
    ILoyaltyPolicyFactoryProvider loyaltyFactories,
    IDeliveryStrategyResolver deliveryStrategies,
    ICheckoutValidator validator,
    IOrderBuilderFactory orderBuilders,
    IPaymentGateway paymentGateway,
    IInventoryService inventory,
    IUnitOfWork unitOfWork,
    IDomainEventPublisher events,
    TimeProvider clock) : ICheckoutFacade
{
    public async Task<CheckoutPreviewDto> PreviewAsync(int userId, CheckoutCommand command, CancellationToken ct = default)
    {
        var session = await PrepareAsync(userId, command, createPrescription: false, ct);

        var lines = session.Pricing.Lines
            .Select(l =>
            {
                var item = session.Cart!.FindItem(l.Line.ProductId)!;
                return new CheckoutPreviewLineDto(
                    l.Line.ProductId, item.Product!.Name, l.Line.UnitPrice, l.Line.Quantity,
                    l.Discount, l.PromotionTitle, l.Total, item.Product.RequiresPrescription);
            })
            .ToList();

        var now = LocalNow();
        var options = deliveryStrategies.All
            .OrderBy(s => s.Method)
            .Select(s => new DeliveryOptionDto(
                s.Method,
                s.DisplayName,
                s.CalculateFee(session.Pricing.GoodsTotal, session.Loyalty.CreateDeliveryFeePolicy()),
                s.Estimate(now).Description))
            .ToList();

        var bonusPolicy = session.Loyalty.CreateBonusPolicy();
        return new CheckoutPreviewDto(
            lines,
            session.Pricing.Subtotal,
            session.Pricing.PromotionDiscount,
            session.Pricing.LoyaltyDiscount,
            session.Card?.BonusBalance ?? 0m,
            bonusPolicy.GetMaxRedeemable(session.Pricing.GoodsTotal, session.Card?.BonusBalance ?? 0m),
            session.Pricing.BonusesRedeemed,
            session.DeliveryFee,
            session.Pricing.Total + session.DeliveryFee,
            session.BonusesToAccrue,
            lines.Any(l => l.RequiresPrescription),
            options,
            session.Issues);
    }

    public async Task<OrderDto> PlaceOrderAsync(int userId, CheckoutCommand command, CancellationToken ct = default)
    {
        if (command.PaymentMethod == PaymentMethod.Card && command.Card is null)
            throw new BusinessRuleException("Вкажіть дані картки для оплати.");

        await using var transaction = await unitOfWork.BeginTransactionAsync(ct);

        var session = await PrepareAsync(userId, command, createPrescription: true, ct);
        if (session.Issues.Count > 0) throw new CheckoutValidationException(session.Issues);

        var order = orderBuilders.Create()
            .ForCustomer(userId, session.Category)
            .FromCart(session.Cart!, session.Pricing)
            .WithDelivery(session.DeliveryInfo!)
            .WithPrescription(session.Prescription?.Id)
            .WithComment(command.Comment)
            .WithCharges(session.DeliveryFee, session.Pricing.BonusesRedeemed, session.BonusesToAccrue)
            .PayWith(command.PaymentMethod)
            .Build();

        await inventory.ReserveForPickupAsync(order, ct);
        await orders.AddAsync(order, ct);
        await unitOfWork.SaveChangesAsync(ct);

        if (order.BonusesRedeemed > 0)
            session.Card!.Redeem(order.BonusesRedeemed, $"Оплата замовлення {order.Number}", order.Id);

        session.Cart!.Clear();
        await unitOfWork.SaveChangesAsync(ct);

        if (command.PaymentMethod == PaymentMethod.Card)
            await ChargeAsync(order, command.Card!, transaction, ct);

        await transaction.CommitAsync(ct);

        await events.PublishAsync(new OrderStatusChangedEvent(
            order.Id, order.Number, order.UserId, null, order.Status, order.Delivery.Method, null), ct);

        var pharmacy = order.Delivery.PharmacyId is { } pharmacyId ? await pharmacies.GetByIdAsync(pharmacyId, ct) : null;
        return OrderMapper.ToDto(order, pharmacy);
    }

    private async Task ChargeAsync(Order order, CardData card, ITransaction transaction, CancellationToken ct)
    {
        var result = await paymentGateway.ChargeAsync(new PaymentCharge(order.Number, order.Total, card.Number, card.Holder), ct);
        if (!result.Succeeded)
        {
            await transaction.RollbackAsync(ct);
            throw new BusinessRuleException(result.Error ?? "Оплата не пройшла.");
        }

        order.Payment!.MarkPaid(result.TransactionId!);
        try
        {
            await unitOfWork.SaveChangesAsync(ct);
        }
        catch
        {
            await paymentGateway.RefundAsync(result.TransactionId!, order.Total, CancellationToken.None);
            throw;
        }
    }

    private async Task<CheckoutSession> PrepareAsync(int userId, CheckoutCommand command, bool createPrescription, CancellationToken ct)
    {
        var cart = await carts.GetByUserIdAsync(userId, ct);
        var card = await loyaltyCards.GetByUserIdAsync(userId, ct: ct);
        var category = card?.Category ?? CustomerCategory.Regular;
        var loyalty = loyaltyFactories.GetFactory(category);
        var strategy = deliveryStrategies.Resolve(command.Delivery.Method);
        var prescription = await ResolvePrescriptionAsync(userId, command, createPrescription, ct);

        var breakdown = await pricing.CalculateAsync(
            new PricingRequest(CartMapper.ToPriceLines(cart), category, command.BonusesToRedeem, card?.BonusBalance ?? 0m), ct);

        var context = new CheckoutContext(
            userId, cart, strategy, command.Delivery, prescription,
            breakdown.GoodsTotal, command.BonusesToRedeem, card?.BonusBalance ?? 0m,
            DateOnly.FromDateTime(LocalNow()));
        var issues = await validator.ValidateAsync(context, ct);

        var deliveryFee = strategy.CalculateFee(breakdown.GoodsTotal, loyalty.CreateDeliveryFeePolicy());
        var bonusesToAccrue = loyalty.CreateBonusPolicy().CalculateAccrual(breakdown.Total);

        return new CheckoutSession(cart, card, category, loyalty, prescription, breakdown,
            context.DeliveryInfo, deliveryFee, bonusesToAccrue, issues);
    }

    private async Task<Prescription?> ResolvePrescriptionAsync(int userId, CheckoutCommand command, bool create, CancellationToken ct)
    {
        if (command.PrescriptionId is { } id)
        {
            var existing = await prescriptions.GetByIdAsync(id, ct);
            return existing?.UserId == userId ? existing : null;
        }

        if (command.NewPrescription is not { } data) return null;

        Prescription prescription;
        try
        {
            prescription = Prescription.Create(userId, data.Number, data.DoctorName, data.IssuedOn, data.ValidUntil, null);
        }
        catch (DomainException e)
        {
            throw new BusinessRuleException(e.Message);
        }

        if (!create) return prescription;

        await prescriptions.AddAsync(prescription, ct);
        await unitOfWork.SaveChangesAsync(ct);
        return prescription;
    }

    private DateTime LocalNow()
    {
        var utc = clock.GetUtcNow().UtcDateTime;
        return TimeZoneInfo.TryFindSystemTimeZoneById("Europe/Kyiv", out var kyiv)
            ? TimeZoneInfo.ConvertTimeFromUtc(utc, kyiv)
            : utc;
    }

    private record CheckoutSession(
        Cart? Cart,
        LoyaltyCard? Card,
        CustomerCategory Category,
        ILoyaltyPolicyFactory Loyalty,
        Prescription? Prescription,
        PriceBreakdown Pricing,
        DeliveryInfo? DeliveryInfo,
        decimal DeliveryFee,
        decimal BonusesToAccrue,
        IReadOnlyList<CheckoutIssue> Issues);
}
