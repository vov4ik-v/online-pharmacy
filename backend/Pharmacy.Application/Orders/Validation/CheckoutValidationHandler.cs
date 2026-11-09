namespace Pharmacy.Application.Orders.Validation;

public abstract class CheckoutValidationHandler
{
    private CheckoutValidationHandler? _next;

    public CheckoutValidationHandler SetNext(CheckoutValidationHandler next)
    {
        _next = next;
        return next;
    }

    public async Task HandleAsync(CheckoutContext context, CancellationToken ct = default)
    {
        var proceed = await CheckAsync(context, ct);
        if (proceed && _next is not null) await _next.HandleAsync(context, ct);
    }

    protected abstract Task<bool> CheckAsync(CheckoutContext context, CancellationToken ct);
}
