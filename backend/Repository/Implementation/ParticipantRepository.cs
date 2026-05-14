using Microsoft.EntityFrameworkCore;
using Eventra.Data.Interface;
using Eventra.Models;

namespace Eventra.Data.Implementation
{
    public class ParticipantRepository : GenericRepository<Participant>, IParticipantRepository
    {
        public ParticipantRepository(AppDbContext context) : base(context) { }

        public async Task<Participant?> FindByUserIdWithUserAndTicketsAsync(Guid userId)
            => await _dbSet.Include(p => p.User)
                           .Include(p => p.Tickets)
                           .FirstOrDefaultAsync(p => p.UserId == userId);
    }
}
