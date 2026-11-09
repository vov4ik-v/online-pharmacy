namespace Pharmacy.Application.Orders.Validation;

public class StockAvailabilityHandler : CheckoutValidationHandler
{
    protected override Task<bool> CheckAsync(CheckoutContext context, CancellationToken ct)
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
        return Task.FromResult(true);
    }
}
