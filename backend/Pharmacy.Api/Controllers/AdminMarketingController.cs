using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pharmacy.Api.Contracts;
using Pharmacy.Api.Infrastructure;
using Pharmacy.Application.Admin.Marketing;
using Pharmacy.Application.Common;

namespace Pharmacy.Api.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize(Policy = AuthPolicies.Admin)]
public class AdminMarketingController(IAdminPromotionService promotions, IAdminCustomerService customers) : ControllerBase
{
    [HttpGet("promotions")]
    public async Task<ActionResult<IReadOnlyList<PromotionDto>>> Promotions(CancellationToken ct) =>
        Ok(await promotions.GetAllAsync(ct));

    [HttpPost("promotions")]
    public async Task<ActionResult<PromotionDto>> CreatePromotion(SavePromotionRequest request, CancellationToken ct) =>
        Ok(await promotions.CreateAsync(request.ToCommand(), ct));

    [HttpPut("promotions/{id:int}")]
    public async Task<ActionResult<PromotionDto>> UpdatePromotion(int id, SavePromotionRequest request, CancellationToken ct) =>
        Ok(await promotions.UpdateAsync(id, request.ToCommand(), ct));

    [HttpPatch("promotions/{id:int}/enabled")]
    public async Task<ActionResult<PromotionDto>> SetEnabled(int id, SetEnabledRequest request, CancellationToken ct) =>
        Ok(await promotions.SetEnabledAsync(id, request.Enabled!.Value, ct));

    [HttpDelete("promotions/{id:int}")]
    public async Task<IActionResult> DeletePromotion(int id, CancellationToken ct)
    {
        await promotions.DeleteAsync(id, ct);
        return NoContent();
    }

    [HttpGet("customers")]
    public async Task<ActionResult<PagedResult<AdminCustomerDto>>> Customers([FromQuery] AdminCustomerSearchRequest request, CancellationToken ct) =>
        Ok(await customers.SearchAsync(
            string.IsNullOrWhiteSpace(request.Search) ? null : request.Search.Trim(), request.Category, request.Page, request.PageSize, ct));

    [HttpPut("customers/{id:int}/category")]
    public async Task<IActionResult> SetCategory(int id, SetCategoryRequest request, CancellationToken ct)
    {
        await customers.SetCategoryAsync(id, request.Category!.Value, ct);
        return NoContent();
    }

    [HttpPost("customers/{id:int}/bonuses")]
    public async Task<ActionResult<decimal>> AdjustBonuses(int id, AdjustBonusesRequest request, CancellationToken ct) =>
        Ok(await customers.AdjustBonusesAsync(id, request.Amount, request.Reason, ct));
}
