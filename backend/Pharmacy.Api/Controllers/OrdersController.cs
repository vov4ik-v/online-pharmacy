using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pharmacy.Api.Contracts;
using Pharmacy.Api.Infrastructure;
using Pharmacy.Application.Orders;
using Pharmacy.Application.Orders.Checkout;

namespace Pharmacy.Api.Controllers;

[ApiController]
[Route("api/orders")]
[Authorize(Policy = AuthPolicies.Customer)]
public class OrdersController(
    ICheckoutService checkout,
    IOrderQueryService orders,
    IOrderLifecycleService lifecycle,
    IRepeatOrderService repeatOrders) : ControllerBase
{
    [HttpPost("preview")]
    public async Task<ActionResult<CheckoutPreviewDto>> Preview(CheckoutRequest request, CancellationToken ct) =>
        Ok(await checkout.PreviewAsync(User.GetUserId(), request.ToCommand(), ct));

    [HttpPost]
    public async Task<ActionResult<OrderDto>> Place(CheckoutRequest request, CancellationToken ct)
    {
        var order = await checkout.PlaceOrderAsync(User.GetUserId(), request.ToCommand(), ct);
        return CreatedAtAction(nameof(Get), new { id = order.Id }, order);
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<OrderListItemDto>>> List(CancellationToken ct) =>
        Ok(await orders.GetMyOrdersAsync(User.GetUserId(), ct));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<OrderDto>> Get(int id, CancellationToken ct) =>
        Ok(await orders.GetMyOrderAsync(User.GetUserId(), id, ct));

    [HttpPost("{id:int}/cancel")]
    public async Task<ActionResult<OrderDto>> Cancel(int id, CancelOrderRequest request, CancellationToken ct) =>
        Ok(await lifecycle.CancelByCustomerAsync(User.GetUserId(), id, request.Reason, ct));

    [HttpPost("{id:int}/repeat")]
    public async Task<ActionResult<RepeatOrderResultDto>> Repeat(int id, CancellationToken ct) =>
        Ok(await repeatOrders.RepeatAsync(User.GetUserId(), id, ct));
}
