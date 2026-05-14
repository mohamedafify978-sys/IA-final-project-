using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Eventra.DTOs;
using Eventra.DTOs.adminDtos;
using Eventra.DTOs.Event;
using Eventra.Models;
using Eventra.Services.Interfaces;
namespace Eventra.Controllers
{
    [Route("api/admin")]
    [Authorize(Roles = "Admin")]
    public class AdminController : BaseController
    {
        private readonly IAdminService _admin;
        public AdminController(IAdminService admin) => _admin = admin;
        /// GET /api/admin/stats
        [HttpGet("stats")]
        public async Task<IActionResult> GetStats()
        {
            var result = await _admin.GetStatsAsync();
            return result.Success ? Ok(result) : BadRequest(result);
        }

        
        // ── Users ────────────────────────────────────────────────
        /// GET /api/admin/users?page=1&pageSize=10
        [HttpGet("users")]
        public async Task<IActionResult> GetAllUsers([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
            => Ok(await _admin.GetAllUsersAsync(page, pageSize));

        /// GET /api/admin/users/{id}/organizer
        [HttpGet("users/{id:guid}/organizer")]
        public async Task<IActionResult> GetOrganizerDetails(Guid id)
        {
            var result = await _admin.ViewOrganizerDetailsAsync(id);
            return result.Success ? Ok(result) : NotFound(result);
        }

        /// GET /api/admin/users/{id:guid}/participant
        [HttpGet("users/{id:guid}/participant")]
        public async Task<IActionResult> GetParticipantDetails(Guid id)
        {
            var result = await _admin.ViewParticipantDetailsAsync(id);
            return result.Success ? Ok(result) : NotFound(result);
        }

        /// PUT /api/admin/users/{id:guid}/block
        [HttpPut("users/{id:guid}/block")]
        public async Task<IActionResult> BlockUser(Guid id, [FromBody] BlockUserDto dto)
        {
            var result = await _admin.BlockUserAsync(id, CurrentUserId, dto.Reason);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        /// PUT /api/admin/users/{id:guid}/unblock
        [HttpPut("users/{id:guid}/unblock")]
        public async Task<IActionResult> UnblockUser(Guid id)
        {
            var result = await _admin.UnblockUserAsync(id, CurrentUserId);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        /// DELETE /api/admin/users/{id} 
        [HttpDelete("users/{id:guid}")]
        public async Task<IActionResult> DeleteUser(Guid id)
        {
            var result = await _admin.DeleteUserAsync(id, CurrentUserId);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        //// ── Organizer Approval ───────────────────────────────────
        /// GET /api/admin/organizers/pending
        [HttpGet("organizers/pending")]
        public async Task<IActionResult> GetPendingOrganizers([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
            => Ok(await _admin.GetPendingOrganizersAsync(page, pageSize));

        /// PUT /api/admin/organizers/{id}/approve
        [HttpPut("organizers/{id:guid}/approve")]
        public async Task<IActionResult> ApproveOrganizer(Guid id)
        {
            var result = await _admin.ApproveOrganizerAsync(id, CurrentUserId);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        /// PUT /api/admin/organizers/{id}/reject
        [HttpPut("organizers/{id:guid}/reject")]
        public async Task<IActionResult> RejectOrganizer(Guid id, [FromBody] RejectDto dto)
        {
            var result = await _admin.RejectOrganizerAsync(id, CurrentUserId, dto.Reason);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        // ── Event Approval ───────────────────────────────────────
        /// GET /api/admin/events
        [HttpGet("events")]
        public async Task<IActionResult> GetAllEvents([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
            => Ok(await _admin.GetAllEventsAsync(page, pageSize));

        /// GET /api/admin/events/pending
        [HttpGet("events/pending")]
        public async Task<IActionResult> GetPendingEvents([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
            => Ok(await _admin.GetPendingEventsAsync(page, pageSize));

        /// PUT /api/admin/events/{id}/approve
        [HttpPut("events/{id:guid}/approve")]
        public async Task<IActionResult> ApproveEvent(Guid id)
        {
            var result = await _admin.ApproveEventAsync(id, CurrentUserId);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        /// PUT /api/admin/events/{id}/reject
        [HttpPut("events/{id:guid}/reject")]
        public async Task<IActionResult> RejectEvent(Guid id, [FromBody] RejectDto dto)
        {
            var result = await _admin.RejectEventAsync(id, CurrentUserId, dto.Reason);
            return result.Success ? Ok(result) : BadRequest(result);
        }


    }

}
