using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pharmacy.Api.Contracts;
using Pharmacy.Api.Infrastructure;
using Pharmacy.Application.Subscriptions;

namespace Pharmacy.Api.Controllers;

[ApiController]
[Route("api/subscriptions")]
[Authorize(Policy = AuthPolicies.Customer)]
public class SubscriptionsController(ISubscriptionService subscriptions) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<SubscriptionDto>>> Mine(CancellationToken ct) =>
        Ok(await subscriptions.GetMineAsync(User.GetUserId(), ct));

    [HttpPost]
    public async Task<ActionResult<SubscriptionDto>> Subscribe(SubscribeRequest request, CancellationToken ct) =>
        Ok(await subscriptions.SubscribeAsync(User.GetUserId(), request.ProductId, request.PharmacyId, ct));

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Unsubscribe(int id, CancellationToken ct)
    {
        await subscriptions.UnsubscribeAsync(User.GetUserId(), id, ct);
        return NoContent();
    }
}
