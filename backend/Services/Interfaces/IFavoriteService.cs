using Eventra.DTOs;
using Eventra.DTOs.Event;
using Eventra.Models;

namespace Eventra.Services.Interfaces
{
    public interface IFavoriteService
    {
        Task<ServiceResult<Favorite>> AddAsync(Guid eventId, Guid participantId);
        Task<ServiceResult> RemoveAsync(Guid eventId, Guid participantId);
        Task<ServiceResult<List<EventrasponseDto>>> GetMyFavoritesAsync(Guid participantId);
    }
}
