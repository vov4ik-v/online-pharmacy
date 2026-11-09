using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pharmacy.Api.Infrastructure;
using Pharmacy.Application.Loyalty;

namespace Pharmacy.Api.Controllers;

[ApiController]
[Route("api/loyalty")]
public class LoyaltyController(ILoyaltyService loyalty) : ControllerBase
{
    [HttpGet("categories")]
    public ActionResult<IReadOnlyList<LoyaltyRulesDto>> Categories() => Ok(loyalty.GetAllRules());

    [Authorize(Policy = AuthPolicies.Customer)]
    [HttpGet("me")]
    public async Task<ActionResult<LoyaltyCardDto>> Me(CancellationToken ct) =>
        Ok(await loyalty.GetMyCardAsync(User.GetUserId(), ct));
}
