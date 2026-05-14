using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Eventra.Controllers;
using Eventra.Services.Interfaces;

namespace Eventra.Controllers
{
    [Route("api/favorites")]
    [Authorize(Roles = "Participant")]
    public class FavoriteController : BaseController
    {
        private readonly IFavoriteService _favs;
        public FavoriteController(IFavoriteService favs) => _favs = favs;

        /// GET /api/favorites
        [HttpGet]
        public async Task<IActionResult> GetMyFavorites()
            => Ok(await _favs.GetMyFavoritesAsync(CurrentUserId));

        /// POST /api/favorites/{eventId}
        [HttpPost("{eventId:guid}")]
        public async Task<IActionResult> Add(Guid eventId)
        {
            var result = await _favs.AddAsync(eventId, CurrentUserId);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        /// DELETE /api/favorites/{eventId}
        [HttpDelete("{eventId:guid}")]
        public async Task<IActionResult> Remove(Guid eventId)
        {
            var result = await _favs.RemoveAsync(eventId, CurrentUserId);
            return result.Success ? Ok(result) : BadRequest(result);
        }
    }

}
