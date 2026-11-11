using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pharmacy.Api.Contracts;
using Pharmacy.Api.Infrastructure;
using Pharmacy.Application.Prescriptions;

namespace Pharmacy.Api.Controllers;

[ApiController]
[Route("api/prescriptions")]
[Authorize(Policy = AuthPolicies.Customer)]
public class PrescriptionsController(IPrescriptionService prescriptions) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<PrescriptionDto>>> Mine(CancellationToken ct) =>
        Ok(await prescriptions.GetMineAsync(User.GetUserId(), ct));

    [HttpPost]
    public async Task<ActionResult<PrescriptionDto>> Create(CreatePrescriptionRequest request, CancellationToken ct) =>
        Ok(await prescriptions.CreateAsync(User.GetUserId(), request.ToCommand(), ct));

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await prescriptions.DeleteAsync(User.GetUserId(), id, ct);
        return NoContent();
    }
}
