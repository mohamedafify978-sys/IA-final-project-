using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Eventra.Controllers;
using Eventra.DTOs.Review;
using Eventra.Services.Interfaces;

namespace Eventra.Controllers
{
    [Route("api/reviews")]
    public class ReviewController : BaseController
    {
        private readonly IReviewService _reviews;
        public ReviewController(IReviewService reviews) => _reviews = reviews;

        /// GET /api/reviews/event/{eventId}
        [HttpGet("event/{eventId:guid}")]
        public async Task<IActionResult> GetByEvent(Guid eventId)
            => Ok(await _reviews.GetByEventAsync(eventId));

        /// POST /api/reviews
        [HttpPost]
        [Authorize(Roles = "Participant")]
        public async Task<IActionResult> Create([FromBody] CreateReviewDto dto)
        {
            var result = await _reviews.CreateAsync(dto, CurrentUserId);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        /// PUT /api/reviews/{id}
        [HttpPut("{id:guid}")]
        [Authorize(Roles = "Participant")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateReviewDto dto)
        {
            var result = await _reviews.UpdateAsync(id, dto, CurrentUserId);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        /// DELETE /api/reviews/{id}
        [HttpDelete("{id:guid}")]
        [Authorize(Roles = "Participant")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _reviews.DeleteAsync(id, CurrentUserId);
            return result.Success ? Ok(result) : NoContent();
        }
    }
}
