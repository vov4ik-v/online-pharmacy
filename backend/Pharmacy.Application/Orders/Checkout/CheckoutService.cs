using Pharmacy.Application.Carts;
using Pharmacy.Application.Common;
using Pharmacy.Application.Common.Exceptions;
using Pharmacy.Application.Events;
using Pharmacy.Application.Inventory;
using Pharmacy.Application.Loyalty;
using Pharmacy.Application.Orders.Delivery;
using Pharmacy.Application.Orders.Validation;
using Pharmacy.Application.Pharmacies;
using Pharmacy.Application.Prescriptions;
using Pharmacy.Application.Pricing;
using Pharmacy.Domain.Carts;
using Pharmacy.Domain.Common;
using Pharmacy.Domain.Loyalty;
using Pharmacy.Domain.Orders;
using Pharmacy.Domain.Prescriptions;

namespace Pharmacy.Application.Orders.Checkout;

public class CheckoutService(
    ICartRepository carts,
    ILoyaltyRepository loyaltyCards,
    IPrescriptionRepository prescriptions,
    IPharmacyRepository pharmacies,
    IOrderRepository orders,
    IPricingService pricing,
    IDeliveryStrategyResolver deliveryStrategies,
    ICheckoutValidator validator,
    IOrderNumberGenerator orderNumbers,
    IInventoryService inventory,
    IUnitOfWork unitOfWork,
    IDomainEventPublisher events,
    TimeProvider clock) : ICheckoutService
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
                s.CalculateFee(session.Pricing.Total, session.Loyalty),
                s.Estimate(now).Description))
            .ToList();

        return new CheckoutPreviewDto(
            lines,
            session.Pricing.Subtotal,
            session.Pricing.PromotionDiscount,
            session.Pricing.LoyaltyDiscount,
            session.DeliveryFee,
            session.Pricing.Total + session.DeliveryFee,
            session.BonusesToAccrue,
            lines.Any(l => l.RequiresPrescription),
            options,
            session.Issues);
    }

    public async Task<OrderDto> PlaceOrderAsync(int userId, CheckoutCommand command, CancellationToken ct = default)
    {
        await using var transaction = await unitOfWork.BeginTransactionAsync(ct);

        var session = await PrepareAsync(userId, command, createPrescription: true, ct);
        if (session.Issues.Count > 0) throw new CheckoutValidationException(session.Issues);

        var items = session.Cart!.Items
            .Select(i => new OrderItem(i.Product!, i.Quantity, session.Pricing.For(i.ProductId)?.Discount ?? 0m))
            .ToList();
        var order = Order.Create(
            orderNumbers.Next(), userId, session.Category, session.DeliveryInfo!, items,
            session.Prescription?.Id, command.Comment);
        order.ApplyCharges(session.DeliveryFee, session.BonusesToAccrue);
        order.AttachPayment(command.PaymentMethod);

        await inventory.ReserveForPickupAsync(order, ct);
        await orders.AddAsync(order, ct);
        await unitOfWork.SaveChangesAsync(ct);

        session.Cart!.Clear();
        await unitOfWork.SaveChangesAsync(ct);

        await transaction.CommitAsync(ct);

        await events.PublishAsync(new OrderStatusChangedEvent(
            order.Id, order.Number, order.UserId, null, order.Status, order.Delivery.Method, null), ct);

        var pharmacy = order.Delivery.PharmacyId is { } pharmacyId ? await pharmacies.GetByIdAsync(pharmacyId, ct) : null;
        return OrderMapper.ToDto(order, pharmacy);
    }

    private async Task<CheckoutSession> PrepareAsync(int userId, CheckoutCommand command, bool createPrescription, CancellationToken ct)
    {
        var cart = await carts.GetByUserIdAsync(userId, ct);
        var card = await loyaltyCards.GetByUserIdAsync(userId, ct: ct);
        var category = card?.Category ?? CustomerCategory.Regular;
        var loyalty = LoyaltyRules.For(category);
        var strategy = deliveryStrategies.Resolve(command.Delivery.Method);
        var prescription = await ResolvePrescriptionAsync(userId, command, createPrescription, ct);

        var breakdown = await pricing.CalculateAsync(
            new PricingRequest(CartMapper.ToPriceLines(cart), category), ct);

        var context = new CheckoutContext(
            userId, cart, strategy, command.Delivery, prescription,
            breakdown.Total, DateOnly.FromDateTime(LocalNow()));
        var issues = await validator.ValidateAsync(context, ct);

        var deliveryFee = strategy.CalculateFee(breakdown.Total, loyalty);
        var bonusesToAccrue = loyalty.CalculateAccrual(breakdown.Total);

        return new CheckoutSession(cart, category, loyalty, prescription, breakdown,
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
        CustomerCategory Category,
        LoyaltyRule Loyalty,
        Prescription? Prescription,
        PriceBreakdown Pricing,
        DeliveryInfo? DeliveryInfo,
        decimal DeliveryFee,
        decimal BonusesToAccrue,
        IReadOnlyList<CheckoutIssue> Issues);
}
