using Microsoft.AspNetCore.Mvc;
using Pharmacy.Api.Contracts;
using Pharmacy.Application.Pharmacies;

namespace Pharmacy.Api.Controllers;

[ApiController]
[Route("api/pharmacies")]
public class PharmaciesController(IPharmacyService pharmacies) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<PharmacyDto>>> GetAll([FromQuery] LocationRequest location, CancellationToken ct) =>
        Ok(await pharmacies.GetPharmaciesAsync(location.ToGeoPoint(), ct));
}
