using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pharmacy.Api.Infrastructure;
using Pharmacy.Application.Auth;
using Pharmacy.Domain.Users;

namespace Pharmacy.Api.Controllers;

[ApiController]
[Route("api/admin/users")]
[Authorize(Policy = AuthPolicies.Admin)]
public class AdminUsersController(IUserQueryService users) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<UserDto>>> GetAll([FromQuery] UserRole? role, CancellationToken ct) =>
        Ok(await users.GetUsersAsync(role, ct));
}
