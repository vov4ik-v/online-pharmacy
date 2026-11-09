using Pharmacy.Application.Common.Exceptions;
using Pharmacy.Domain.Common;

namespace Pharmacy.Application.Orders.Validation;

public class DeliveryAddressHandler : CheckoutValidationHandler
{
    protected override async Task<bool> CheckAsync(CheckoutContext context, CancellationToken ct)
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
}
