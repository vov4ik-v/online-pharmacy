namespace Pharmacy.Application.Orders.Validation;

public interface ICheckoutValidator
{
    Task<IReadOnlyList<CheckoutIssue>> ValidateAsync(CheckoutContext context, CancellationToken ct = default);
}

public class CheckoutValidator : ICheckoutValidator
{
    private readonly CheckoutValidationHandler _chain;

    public CheckoutValidator()
    {
        _chain = new CartNotEmptyHandler();
        _chain
            .SetNext(new DeliveryAddressHandler())
            .SetNext(new StockAvailabilityHandler())
            .SetNext(new PrescriptionHandler())
            .SetNext(new OrderLimitsHandler());
    }

    public async Task<IReadOnlyList<CheckoutIssue>> ValidateAsync(CheckoutContext context, CancellationToken ct = default)
    {
        await _chain.HandleAsync(context, ct);
        return context.Issues;
    }
}
