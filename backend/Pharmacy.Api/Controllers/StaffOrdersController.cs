using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pharmacy.Api.Contracts;
using Pharmacy.Api.Infrastructure;
using Pharmacy.Application.Common;
using Pharmacy.Application.Orders;

namespace Pharmacy.Api.Controllers;

[ApiController]
[Route("api/staff/orders")]
[Authorize(Policy = AuthPolicies.Staff)]
public class StaffOrdersController(IStaffOrderService orders, IOrderLifecycleService lifecycle) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResult<StaffOrderListItemDto>>> Search([FromQuery] StaffOrderSearchRequest request, CancellationToken ct) =>
        Ok(await orders.SearchAsync(User.ToStaffActor(), request.ToFilter(), ct));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<OrderDto>> Get(int id, CancellationToken ct) =>
        Ok(await orders.GetAsync(User.ToStaffActor(), id, ct));

    [HttpPost("{id:int}/actions")]
    public async Task<ActionResult<OrderDto>> Apply(int id, OrderActionRequest request, CancellationToken ct) =>
        Ok(await lifecycle.ApplyStaffActionAsync(User.ToStaffActor(), id, request.Action!.Value, request.Comment, ct));

    [HttpPost("{id:int}/prescription")]
    public async Task<ActionResult<OrderDto>> ReviewPrescription(int id, PrescriptionReviewRequest request, CancellationToken ct) =>
        Ok(await lifecycle.ReviewPrescriptionAsync(User.ToStaffActor(), id, request.Approve!.Value, request.Comment, ct));
}
