using Pharmacy.Domain.Orders;

namespace Pharmacy.Application.Orders.Validation;

public class OrderLimitsHandler : CheckoutValidationHandler
{
    public const decimal MinCourierOrder = 150m;
    public const decimal MaxOrderTotal = 50000m;
    public const int MaxItemsQuantity = 60;

    protected override Task<bool> CheckAsync(CheckoutContext context, CancellationToken ct)
    {
        if (context.Delivery.Method == DeliveryMethod.Courier && context.GoodsTotal < MinCourierOrder)
            context.AddIssue("limits.courier_minimum",
                $"Мінімальна сума для кур'єрської доставки {MinCourierOrder:0} грн.");

        if (context.GoodsTotal > MaxOrderTotal)
            context.AddIssue("limits.max_total", $"Сума замовлення не може перевищувати {MaxOrderTotal:0} грн.");

        if (context.Cart!.TotalQuantity > MaxItemsQuantity)
            context.AddIssue("limits.max_quantity", $"В одному замовленні не більше {MaxItemsQuantity} одиниць товару.");

        if (context.BonusesRequested < 0)
            context.AddIssue("limits.bonuses_negative", "Кількість бонусів не може бути від'ємною.");
        else if (context.BonusesRequested > context.BonusBalance)
            context.AddIssue("limits.bonuses_balance",
                $"На картці лише {context.BonusBalance:0.##} бонусів.");

        return Task.FromResult(true);
    }
}
