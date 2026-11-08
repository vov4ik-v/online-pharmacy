using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pharmacy.Api.Infrastructure;
using Pharmacy.Application.Pharmacies;

namespace Pharmacy.Api.Controllers;

[ApiController]
[Route("api/pharmacist")]
[Authorize(Policy = AuthPolicies.Pharmacist)]
public class PharmacistController(IPharmacyService pharmacies) : ControllerBase
{
    [HttpGet("pharmacy")]
    public async Task<ActionResult<PharmacyDto>> MyPharmacy(CancellationToken ct) =>
        Ok(await pharmacies.GetPharmacyAsync(User.GetPharmacyId(), ct));
}
