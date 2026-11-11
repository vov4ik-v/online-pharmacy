using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pharmacy.Api.Contracts;
using Pharmacy.Api.Infrastructure;
using Pharmacy.Application.Common;
using Pharmacy.Application.Inventory;
using Pharmacy.Application.Pharmacies;

namespace Pharmacy.Api.Controllers;

[ApiController]
[Route("api/pharmacist")]
[Authorize(Policy = AuthPolicies.Pharmacist)]
public class PharmacistController(IPharmacyService pharmacies, IPharmacyStockService stocks) : ControllerBase
{
    [HttpGet("pharmacy")]
    public async Task<ActionResult<PharmacyDto>> MyPharmacy(CancellationToken ct) =>
        Ok(await pharmacies.GetPharmacyAsync(User.GetPharmacyId(), ct));

    [HttpGet("stocks")]
    public async Task<ActionResult<PagedResult<PharmacyStockItemDto>>> Stocks(
        [FromQuery] PharmacyStockSearchRequest request, CancellationToken ct) =>
        Ok(await stocks.SearchAsync(request.ToFilter(User.GetPharmacyId()), ct));

    [HttpPut("stocks/{productId:int}")]
    public async Task<ActionResult<PharmacyStockItemDto>> SetQuantity(int productId, SetStockQuantityRequest request, CancellationToken ct) =>
        Ok(await stocks.SetQuantityAsync(User.GetPharmacyId(), productId, request.Quantity, ct));
}
