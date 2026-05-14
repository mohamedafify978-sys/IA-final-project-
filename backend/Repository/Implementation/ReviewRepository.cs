using Microsoft.EntityFrameworkCore;
using Eventra.Data.Interface;
using Eventra.Models;

namespace Eventra.Data.Implementation
{
    public class ReviewRepository : GenericRepository<Review>, IReviewRepository
    {
        public ReviewRepository(AppDbContext context) : base(context) { }

        public async Task<IEnumerable<Review>> GetByEventWithDetailsAsync(Guid eventId)
            => await _dbSet
                .Include(r => r.Participant).ThenInclude(p => p.User)
                .Include(r => r.Event)
                .Where(r => r.EventId == eventId)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();

        public async Task<Review?> FindByIdAndParticipantAsync(Guid reviewId, Guid participantId)
            => await _dbSet.FirstOrDefaultAsync(r => r.ReviewId == reviewId && r.ParticipantId == participantId);

        public async Task<bool> ParticipantReviewedAsync(Guid participantId, Guid eventId)
            => await _dbSet.AnyAsync(r => r.ParticipantId == participantId && r.EventId == eventId);
    }
}
