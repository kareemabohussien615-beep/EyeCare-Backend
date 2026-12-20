using EyeCare.Api.Common.Responses;
using EyeCare.Api.DTOs.Records;
using EyeCare.Api.Services.Records;
using EyeCare.Api.Services.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EyeCare.Api.Controllers;

/// <summary>The signed-in user's own notifications, for every role.</summary>
[ApiController]
[Authorize]
[Route("api/v1/notifications")]
public class NotificationsController(IRecordService records, ICurrentUserService currentUser) : ControllerBase
{
    /// <summary>Newest first. ?unreadOnly=true for the unread ones.</summary>
    [HttpGet]
    [ProducesResponseType<ApiResponse<PagedResult<NotificationDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetOwn([FromQuery] NotificationListRequest request, CancellationToken cancellationToken) =>
        Ok(ApiResponse<PagedResult<NotificationDto>>.Ok(
            await records.GetNotificationsAsync(currentUser.UserId, request, cancellationToken)));

    /// <summary>The number on the bell icon.</summary>
    [HttpGet("unread-count")]
    [ProducesResponseType<ApiResponse<UnreadCountDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> UnreadCount(CancellationToken cancellationToken) =>
        Ok(ApiResponse<UnreadCountDto>.Ok(await records.GetUnreadCountAsync(currentUser.UserId, cancellationToken)));
}
