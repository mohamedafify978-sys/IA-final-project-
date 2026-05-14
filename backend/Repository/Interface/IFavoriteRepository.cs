using Eventra.Models;

namespace Eventra.Data.Interface
{
    public interface IFavoriteRepository : IGenericRepository<Favorite>
    {
        Task<bool> ExistsByParticipantAndEventAsync(Guid participantId, Guid eventId);
        Task<Favorite?> FindByParticipantAndEventAsync(Guid participantId, Guid eventId);
        Task<IEnumerable<Favorite>> GetWithEventsByParticipantAsync(Guid participantId);
    }
}
