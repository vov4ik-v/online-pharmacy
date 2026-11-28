using Pharmacy.Application.Common.Exceptions;
using Pharmacy.Domain.Common;
using Pharmacy.Domain.Orders;

namespace Pharmacy.Application.Orders.Validation;

public interface ICheckoutValidator
{
    Task<IReadOnlyList<CheckoutIssue>> ValidateAsync(CheckoutContext context, CancellationToken ct = default);
}

public class CheckoutValidator : ICheckoutValidator
{
    public const decimal MinCourierOrder = 150m;
    public const decimal MaxOrderTotal = 50000m;
    public const int MaxItemsQuantity = 60;

    public async Task<IReadOnlyList<CheckoutIssue>> ValidateAsync(CheckoutContext context, CancellationToken ct = default)
    {
        if (context.Cart is null || context.Cart.IsEmpty)
        {
            context.AddIssue("cart.empty", "Кошик порожній.");
            return context.Issues;
        }

        if (!await ResolveDeliveryAsync(context, ct)) return context.Issues;

        CheckStock(context);
        CheckPrescription(context);
        CheckLimits(context);
        return context.Issues;
    }

    private static async Task<bool> ResolveDeliveryAsync(CheckoutContext context, CancellationToken ct)
    {
        try
        {
            context.DeliveryInfo = await context.Delivery.CreateDeliveryInfoAsync(context.DeliveryRequest, ct);
            return true;
        }
        catch (Exception e) when (e is DomainException or NotFoundException)
        {
            context.AddIssue("delivery.invalid", e.Message);
            return false;
        }
    }

    private static void CheckStock(CheckoutContext context)
    {
        var pharmacyId = context.DeliveryInfo?.PharmacyId;
        foreach (var item in context.Cart!.Items)
        {
            var product = item.Product!;
            var available = context.Delivery.GetAvailableQuantity(product, pharmacyId);
            if (available >= item.Quantity) continue;

            var where = pharmacyId is null ? "в мережі" : "в обраній аптеці";
            context.AddIssue(
                "stock.insufficient",
                available == 0
                    ? $"«{product.Name}» немає {where}."
                    : $"«{product.Name}» {where} доступно лише {available} шт., у кошику {item.Quantity}.",
                product.Id);
        }
    }

    private static void CheckPrescription(CheckoutContext context)
    {
        var rxItems = context.Cart!.Items.Where(i => i.Product!.RequiresPrescription).ToList();
        if (rxItems.Count == 0) return;

        if (context.Delivery.Method == DeliveryMethod.Courier)
            context.AddIssue("prescription.courier",
                "Рецептурні препарати не доставляються кур'єром, оберіть самовивіз з аптеки.");

        var prescription = context.Prescription;
        if (prescription is null || prescription.UserId != context.UserId)
            context.AddIssue("prescription.required",
                $"Для препаратів «{string.Join("», «", rxItems.Select(i => i.Product!.Name))}» потрібен рецепт.");
        else if (!prescription.IsValidOn(context.Today))
            context.AddIssue("prescription.expired", $"Рецепт №{prescription.Number} недійсний на сьогодні.");
    }

    private static void CheckLimits(CheckoutContext context)
    {
        if (context.Delivery.Method == DeliveryMethod.Courier && context.GoodsTotal < MinCourierOrder)
            context.AddIssue("limits.courier_minimum",
                $"Мінімальна сума для кур'єрської доставки {MinCourierOrder:0} грн.");

        if (context.GoodsTotal > MaxOrderTotal)
            context.AddIssue("limits.max_total", $"Сума замовлення не може перевищувати {MaxOrderTotal:0} грн.");

        if (context.Cart!.TotalQuantity > MaxItemsQuantity)
            context.AddIssue("limits.max_quantity", $"В одному замовленні не більше {MaxItemsQuantity} одиниць товару.");
    }
}
