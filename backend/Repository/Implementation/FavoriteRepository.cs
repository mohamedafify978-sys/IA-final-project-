using Microsoft.EntityFrameworkCore;
using Eventra.Data.Interface;
using Eventra.Models;

namespace Eventra.Data.Implementation
{
    public class FavoriteRepository : GenericRepository<Favorite>, IFavoriteRepository
    {
        public FavoriteRepository(AppDbContext context) : base(context) { }

        public async Task<bool> ExistsByParticipantAndEventAsync(Guid participantId, Guid eventId)
            => await _dbSet.AnyAsync(f => f.ParticipantId == participantId && f.EventId == eventId);

        public async Task<Favorite?> FindByParticipantAndEventAsync(Guid participantId, Guid eventId)
            => await _dbSet.FirstOrDefaultAsync(f => f.ParticipantId == participantId && f.EventId == eventId);

        public async Task<IEnumerable<Favorite>> GetWithEventsByParticipantAsync(Guid participantId)
            => await _dbSet
                .Include(f => f.Event).ThenInclude(e => e.Category)
                .Include(f => f.Event).ThenInclude(e => e.Organizer)
                .Where(f => f.ParticipantId == participantId)
                .OrderByDescending(f => f.AddedAt)
                .ToListAsync();
    }
}
