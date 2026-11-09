using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pharmacy.Api.Contracts;
using Pharmacy.Api.Infrastructure;
using Pharmacy.Application.Carts;

namespace Pharmacy.Api.Controllers;

[ApiController]
[Route("api/cart")]
[Authorize(Policy = AuthPolicies.Customer)]
public class CartController(ICartService cart) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<CartDto>> Get(CancellationToken ct) =>
        Ok(await cart.GetCartAsync(User.GetUserId(), ct));

    [HttpPost("items")]
    public async Task<ActionResult<CartDto>> AddItem(AddCartItemRequest request, CancellationToken ct) =>
        Ok(await cart.AddItemAsync(User.GetUserId(), request.ProductId, request.Quantity, ct));

    [HttpPut("items/{productId:int}")]
    public async Task<ActionResult<CartDto>> ChangeQuantity(int productId, ChangeCartItemRequest request, CancellationToken ct) =>
        Ok(await cart.ChangeQuantityAsync(User.GetUserId(), productId, request.Quantity, ct));

    [HttpDelete("items/{productId:int}")]
    public async Task<ActionResult<CartDto>> RemoveItem(int productId, CancellationToken ct) =>
        Ok(await cart.RemoveItemAsync(User.GetUserId(), productId, ct));

    [HttpDelete]
    public async Task<ActionResult<CartDto>> Clear(CancellationToken ct) =>
        Ok(await cart.ClearAsync(User.GetUserId(), ct));
}
