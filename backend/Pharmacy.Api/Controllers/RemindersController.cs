using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pharmacy.Api.Contracts;
using Pharmacy.Api.Infrastructure;
using Pharmacy.Application.Reminders;

namespace Pharmacy.Api.Controllers;

[ApiController]
[Route("api/reminders")]
[Authorize(Policy = AuthPolicies.Customer)]
public class RemindersController(IReminderService reminders) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ReminderDto>>> Mine(CancellationToken ct) =>
        Ok(await reminders.GetMineAsync(User.GetUserId(), ct));

    [HttpPost]
    public async Task<ActionResult<ReminderDto>> Create(ReminderRequest request, CancellationToken ct) =>
        Ok(await reminders.CreateAsync(User.GetUserId(), request.ToCommand(), ct));

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ReminderDto>> Update(int id, ReminderRequest request, CancellationToken ct) =>
        Ok(await reminders.UpdateAsync(User.GetUserId(), id, request.ToCommand(), ct));

    [HttpPatch("{id:int}/active")]
    public async Task<ActionResult<ReminderDto>> SetActive(int id, ReminderActiveRequest request, CancellationToken ct) =>
        Ok(await reminders.SetActiveAsync(User.GetUserId(), id, request.Active!.Value, ct));

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await reminders.DeleteAsync(User.GetUserId(), id, ct);
        return NoContent();
    }
}
