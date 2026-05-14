using Eventra.Models;

namespace Eventra.Data.Interface
{
    public interface IReviewRepository : IGenericRepository<Review>
    {
        Task<IEnumerable<Review>> GetByEventWithDetailsAsync(Guid eventId);
        Task<Review?> FindByIdAndParticipantAsync(Guid reviewId, Guid participantId);
        Task<bool> ParticipantReviewedAsync(Guid participantId, Guid eventId);
    }
}
