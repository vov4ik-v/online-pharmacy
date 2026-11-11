using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pharmacy.Api.Infrastructure;
using Pharmacy.Application.Notifications;

namespace Pharmacy.Api.Controllers;

[ApiController]
[Route("api/notifications")]
[Authorize]
public class NotificationsController(INotificationService notifications) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<NotificationPageDto>> List(
        [FromQuery] bool unreadOnly = false,
        [FromQuery, Range(1, 10000)] int page = 1,
        [FromQuery, Range(1, 100)] int pageSize = 20,
        CancellationToken ct = default) =>
        Ok(await notifications.GetAsync(User.GetUserId(), unreadOnly, page, pageSize, ct));

    [HttpGet("unread-count")]
    public async Task<ActionResult<int>> UnreadCount(CancellationToken ct) =>
        Ok(await notifications.CountUnreadAsync(User.GetUserId(), ct));

    [HttpPatch("{id:int}/read")]
    public async Task<ActionResult<NotificationDto>> MarkRead(int id, CancellationToken ct) =>
        Ok(await notifications.MarkReadAsync(User.GetUserId(), id, ct));

    [HttpPatch("read-all")]
    public async Task<ActionResult<int>> MarkAllRead(CancellationToken ct) =>
        Ok(await notifications.MarkAllReadAsync(User.GetUserId(), ct));
}
