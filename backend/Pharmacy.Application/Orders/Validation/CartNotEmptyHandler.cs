namespace Pharmacy.Application.Orders.Validation;

public class CartNotEmptyHandler : CheckoutValidationHandler
{
    protected override Task<bool> CheckAsync(CheckoutContext context, CancellationToken ct)
    {
        if (context.Cart is null || context.Cart.IsEmpty)
        {
            context.AddIssue("cart.empty", "Кошик порожній.");
            return Task.FromResult(false);
        }
        return Task.FromResult(true);
    }
}
