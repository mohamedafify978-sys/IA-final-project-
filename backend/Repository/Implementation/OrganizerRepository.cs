using Microsoft.EntityFrameworkCore;
using Eventra.Data.Interface;
using Eventra.Models;

namespace Eventra.Data.Implementation
{
    public class OrganizerRepository : GenericRepository<Organizer>, IOrganizerRepository
    {
        public OrganizerRepository(AppDbContext context) : base(context) { }

        public async Task<Organizer?> FindByUserIdWithUserAsync(Guid userId)
            => await _dbSet.Include(o => o.User)
                           .FirstOrDefaultAsync(o => o.UserId == userId);

        public async Task<Organizer?> FindByUserIdWithUserAndEventsAsync(Guid userId)
            => await _dbSet.Include(o => o.User)
                           .Include(o => o.Events)
                           .FirstOrDefaultAsync(o => o.UserId == userId);

        public async Task<(IEnumerable<Organizer> Items, int Total)> GetPendingPagedAsync(int page, int pageSize)
        {
            var query = _dbSet.Include(o => o.User)
                              .Include(o => o.Events)
                              .Where(o => !o.IsApproved)
                              .OrderBy(o => o.User.CreatedAt);
            var total = await query.CountAsync();
            var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
            return (items, total);
        }
    }
}
