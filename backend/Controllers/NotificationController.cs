using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Eventra.Services.Interfaces;
using Eventra.DTOs.Common;
using Eventra.DTOs;

namespace Eventra.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/notifications")]
    // Inheriting from BaseController gives us access to 'CurrentUserId' automatically
    public class NotificationController : BaseController
    {
        private readonly INotificationService _service;

        public NotificationController(INotificationService service)
        {
            _service = service;
        }

        [HttpGet("my")]
        public async Task<IActionResult> GetMy()
        {
            var result = await _service.GetUserNotificationsAsync(CurrentUserId);
            return Ok(ServiceResult<IEnumerable<NotificationResponseDto>>.Ok(result));
        }

    
        [HttpGet("unread-count")]
        public async Task<IActionResult> GetUnreadCount()
        {
            var result = await _service.GetUnreadCountAsync(CurrentUserId);
            return Ok(result);
        }


        [HttpPatch("{id}/read")]
        public async Task<IActionResult> Read(Guid id)
        {
            await _service.MarkAsReadAsync(id);
            return NoContent();
        }

        [HttpPatch("read-all")]
        public async Task<IActionResult> MarkAllAsRead()
        {
            await _service.MarkAllAsReadAsync(CurrentUserId);
            return Ok(ServiceResult.Ok("All notifications marked as read."));
        }

        [HttpPost("event-updated/{eventId:guid}")]
        [Authorize(Roles = "Organizer")]
        public async Task<IActionResult> NotifyUpdate(Guid eventId, [FromQuery] string title)
        {
            await _service.NotifyParticipantsOfUpdateAsync(eventId, title);
            return Ok(new { message = "Participants notified successfully" });
        }
    }
}