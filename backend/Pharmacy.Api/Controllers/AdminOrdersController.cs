using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pharmacy.Api.Contracts;
using Pharmacy.Api.Infrastructure;
using Pharmacy.Application.Common;
using Pharmacy.Application.Orders;

namespace Pharmacy.Api.Controllers;

[ApiController]
[Route("api/admin/orders")]
[Authorize(Policy = AuthPolicies.Admin)]
public class AdminOrdersController(IAdminOrderService orders, IOrderLifecycleService lifecycle) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResult<AdminOrderListItemDto>>> Search([FromQuery] AdminOrderSearchRequest request, CancellationToken ct) =>
        Ok(await orders.SearchAsync(request.ToFilter(), ct));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<OrderDto>> Get(int id, CancellationToken ct) =>
        Ok(await orders.GetAsync(id, ct));

    [HttpPost("{id:int}/actions")]
    public async Task<ActionResult<OrderDto>> Apply(int id, OrderActionRequest request, CancellationToken ct) =>
        Ok(await lifecycle.ApplyActionAsync(User.GetUserId(), id, request.Action!.Value, request.Comment, ct));

    [HttpPost("{id:int}/prescription")]
    public async Task<ActionResult<OrderDto>> ReviewPrescription(int id, PrescriptionReviewRequest request, CancellationToken ct) =>
        Ok(await lifecycle.ReviewPrescriptionAsync(id, request.Approve!.Value, request.Comment, ct));
}
