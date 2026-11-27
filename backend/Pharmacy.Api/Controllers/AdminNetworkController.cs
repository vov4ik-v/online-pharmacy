using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pharmacy.Api.Contracts;
using Pharmacy.Api.Infrastructure;
using Pharmacy.Application.Admin.Network;
using Pharmacy.Application.Common;
using Pharmacy.Application.Inventory;

namespace Pharmacy.Api.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize(Policy = AuthPolicies.Admin)]
public class AdminNetworkController(IAdminNetworkService network, IPharmacyStockService stocks) : ControllerBase
{
    [HttpGet("pharmacies")]
    public async Task<ActionResult<IReadOnlyList<AdminPharmacyDto>>> Pharmacies(CancellationToken ct) =>
        Ok(await network.GetPharmaciesAsync(ct));

    [HttpPost("pharmacies")]
    public async Task<ActionResult<int>> CreatePharmacy(SavePharmacyRequest request, CancellationToken ct) =>
        Ok(await network.CreatePharmacyAsync(request.ToCommand(), ct));

    [HttpPut("pharmacies/{id:int}")]
    public async Task<IActionResult> UpdatePharmacy(int id, SavePharmacyRequest request, CancellationToken ct)
    {
        await network.UpdatePharmacyAsync(id, request.ToCommand(), ct);
        return NoContent();
    }

    [HttpDelete("pharmacies/{id:int}")]
    public async Task<IActionResult> DeletePharmacy(int id, CancellationToken ct)
    {
        await network.DeletePharmacyAsync(id, ct);
        return NoContent();
    }

    [HttpGet("pharmacies/{id:int}/stocks")]
    public async Task<ActionResult<PagedResult<PharmacyStockItemDto>>> Stocks(
        int id, [FromQuery] PharmacyStockSearchRequest request, CancellationToken ct) =>
        Ok(await stocks.SearchAsync(request.ToFilter(id), ct));

    [HttpPut("pharmacies/{id:int}/stocks/{productId:int}")]
    public async Task<ActionResult<PharmacyStockItemDto>> SetStock(
        int id, int productId, SetStockQuantityRequest request, CancellationToken ct) =>
        Ok(await network.SetStockAsync(id, productId, request.Quantity, ct));
}
