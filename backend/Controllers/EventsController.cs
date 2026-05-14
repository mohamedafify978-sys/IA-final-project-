using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Eventra.Controllers;
using Eventra.DTOs.Event;
using Eventra.Services.Interfaces;

namespace Eventra.Controllers
{
    [Route("api/events")]
    public class EventsController : BaseController
    {
        private readonly IEventService _events;
        public EventsController(IEventService events) => _events = events;

        /// GET /api/events?page=1&pageSize=10&categoryId=...&search=...&date=YYYY-MM-DD&location=...
        [HttpGet]
        public async Task<IActionResult> GetPublished(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] Guid? categoryId = null,
            [FromQuery] string? search = null,
            [FromQuery] DateOnly? date = null,
            [FromQuery] string? location = null)
            => Ok(await _events.GetPublishedAsync(page, pageSize, categoryId, search, date, location));

        /// GET /api/events/categories
        [HttpGet("categories")]
        public async Task<IActionResult> GetCategories()
            => Ok(await _events.GetCategoriesAsync());

        /// GET /api/events/{id}
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _events.GetByIdAsync(id);
            return result.Success ? Ok(result) : NotFound(result);
        }

        /// GET /api/events/my  — Organizer: my events
        [HttpGet("my")]
        [Authorize(Roles = "Organizer")]
        public async Task<IActionResult> GetMyEvents([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
            => Ok(await _events.GetMyEventsAsync(CurrentUserId, page, pageSize));

        /// POST /api/events
        [HttpPost]
        [Authorize(Roles = "Organizer")]
        public async Task<IActionResult> Create([FromBody] CreateEventDto dto)
        {
            var result = await _events.CreateAsync(dto, CurrentUserId);
            return result.Success ? CreatedAtAction(nameof(GetById), new { id = result.Data!.EventId }, result) : BadRequest(result);
        }

        /// PUT /api/events/{id}
        [HttpPut("{id:guid}")]
        [Authorize(Roles = "Organizer")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateEventDto dto)
        {
            var result = await _events.UpdateAsync(id, dto, CurrentUserId);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        /// DELETE /api/events/{id}
        [HttpDelete("{id:guid}")]
        [Authorize(Roles = "Organizer")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _events.DeleteAsync(id, CurrentUserId);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        /// POST /api/events/{id}/thumbnail
        [HttpPost("{id:guid}/thumbnail")]
        [Authorize(Roles = "Organizer")]
        public async Task<IActionResult> UploadThumbnail(Guid id, IFormFile file)
        {
            var result = await _events.UploadThumbnailAsync(id, file, CurrentUserId);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        /// POST /api/events/{id}/attachments
        [HttpPost("{id:guid}/attachments")]
        [Authorize(Roles = "Organizer")]
        public async Task<IActionResult> UploadAttachment(Guid id, IFormFile file)
        {
            var result = await _events.UploadAttachmentAsync(id, file, CurrentUserId);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        /// DELETE /api/events/attachments/{attachmentId}
        [HttpDelete("attachments/{attachmentId:guid}")]
        [Authorize(Roles = "Organizer")]
        public async Task<IActionResult> DeleteAttachment(Guid attachmentId)
        {
            var result = await _events.DeleteAttachmentAsync(attachmentId, CurrentUserId);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        /// GET /api/events/{id}/analytics
        [HttpGet("{id:guid}/analytics")]
        [Authorize(Roles = "Organizer")]
        public async Task<IActionResult> GetAnalytics(Guid id)
        {
            var result = await _events.GetAnalyticsAsync(id, CurrentUserId);
            return result.Success ? Ok(result) : BadRequest(result);
        }
    }
}
