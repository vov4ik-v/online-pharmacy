namespace Pharmacy.Application.Orders.Checkout;

public interface ICheckoutService
{
    Task<CheckoutPreviewDto> PreviewAsync(int userId, CheckoutCommand command, CancellationToken ct = default);
    Task<OrderDto> PlaceOrderAsync(int userId, CheckoutCommand command, CancellationToken ct = default);
}
