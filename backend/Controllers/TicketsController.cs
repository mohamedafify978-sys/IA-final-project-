using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Eventra.Controllers;
using Eventra.DTOs.Ticket;

using Eventra.Services.Interfaces;

namespace Eventra.Controllers
{
    [Route("api/tickets")]
    [Authorize]
    public class TicketsController : BaseController
    {
        private readonly ITicketService _tickets;
        public TicketsController(ITicketService tickets) => _tickets = tickets;

        /// POST /api/tickets/purchase
        [HttpPost("purchase")]
        [Authorize(Roles = "Participant")]
        public async Task<IActionResult> Purchase([FromBody] PurchaseTicketDto dto)
        {
            var result = await _tickets.PurchaseAsync(dto, CurrentUserId);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        /// GET /api/tickets/my
        [HttpGet("my")]
        [Authorize(Roles = "Participant")]
        public async Task<IActionResult> GetMyTickets()
            => Ok(await _tickets.GetMyTicketsAsync(CurrentUserId));

        /// GET /api/tickets/{id}
        [HttpGet("{id:guid}")]
        [Authorize(Roles = "Participant")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _tickets.GetByIdAsync(id, CurrentUserId);
            return result.Success ? Ok(result) : NotFound(result);
        }

        /// PUT /api/tickets/{id}/cancel
        [HttpPut("{id:guid}/cancel")]
        [Authorize(Roles = "Participant")]
        public async Task<IActionResult> Cancel(Guid id)
        {
            var result = await _tickets.CancelAsync(id, CurrentUserId);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        /// POST /api/tickets/validate
        [HttpPost("validate")]
        [Authorize(Roles = "Organizer")]
        public async Task<IActionResult> Validate([FromBody] string qrCode)
        {
            var result = await _tickets.ValidateQrAsync(qrCode, CurrentUserId);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        /// POST /api/tickets/scan  — public scan endpoint (no role restriction, just Authorize)
        /// Used by organizer mobile scan page
        [HttpPost("scan")]
        [Authorize(Roles = "Organizer")]
        public async Task<IActionResult> Scan([FromBody] ScanDto dto)
        {
            var result = await _tickets.ValidateQrAsync(dto.QrCode, CurrentUserId);
            return result.Success ? Ok(result) : BadRequest(result);
        }
    }

}
