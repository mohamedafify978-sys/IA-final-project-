using Microsoft.EntityFrameworkCore;
using Eventra.Data.Interface;
using Eventra.Models;

namespace Eventra.Data.Implementation
{
    public class Eventrapository : GenericRepository<Event>, IEventrapository
    {
        public Eventrapository(AppDbContext context) : base(context) { }

        public async Task<Event?> GetByIdWithDetailsAsync(Guid eventId)
            => await _dbSet
                .Include(e => e.Category)
                .Include(e => e.Organizer).ThenInclude(o => o.User)
                .Include(e => e.Reviews)
                .Include(e => e.Attachments)
                .FirstOrDefaultAsync(e => e.EventId == eventId);

        public async Task<Event?> GetByIdAndOrganizerAsync(Guid eventId, Guid organizerId)
            => await _dbSet.FirstOrDefaultAsync(e => e.EventId == eventId && e.OrganizerId == organizerId);

        public async Task<Event?> GetWithTicketsAndReviewsAsync(Guid eventId, Guid organizerId)
            => await _dbSet
                .Include(e => e.Tickets)
                .Include(e => e.Reviews)
                .FirstOrDefaultAsync(e => e.EventId == eventId && e.OrganizerId == organizerId);

        public async Task<Event?> GetByIdWithOrganizerAsync(Guid eventId)
            => await _dbSet
                .Include(e => e.Organizer)
                .FirstOrDefaultAsync(e => e.EventId == eventId);

        public async Task<(IEnumerable<Event> Items, int Total)> GetPublishedPagedAsync(
            int page, int pageSize, Guid? categoryId, string? search, DateOnly? date, string? location)
        {
            var query = _dbSet
                .Include(e => e.Category)
                .Include(e => e.Organizer).ThenInclude(o => o.User)
                .Where(e => e.IsPublished && e.Status == EventStatus.Approved)
                .AsQueryable();

            if (categoryId.HasValue)
                query = query.Where(e => e.CategoryId == categoryId);
            if (!string.IsNullOrEmpty(search))
                query = query.Where(e => e.Title.Contains(search) || e.Location.Contains(search)
                    || (e.VenueName != null && e.VenueName.Contains(search)));
            if (!string.IsNullOrEmpty(location))
                query = query.Where(e => e.Location.Contains(location)
                    || (e.VenueName != null && e.VenueName.Contains(location)));
            if (date.HasValue)
            {
                var start = date.Value.ToDateTime(TimeOnly.MinValue);
                var end   = date.Value.ToDateTime(TimeOnly.MaxValue);
                query = query.Where(e => e.StartDate <= end && e.EndDate >= start);
            }

            var total = await query.CountAsync();
            var items = await query.OrderBy(e => e.StartDate)
                .Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
            return (items, total);
        }

        public async Task<(IEnumerable<Event> Items, int Total)> GetByOrganizerPagedAsync(
            Guid organizerId, int page, int pageSize)
        {
            var query = _dbSet
                .Include(e => e.Category)
                .Include(e => e.Organizer).ThenInclude(o => o.User)
                .Where(e => e.OrganizerId == organizerId)
                .OrderByDescending(e => e.CreatedAt);

            var total = await query.CountAsync();
            var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
            return (items, total);
        }

        public async Task<(IEnumerable<Event> Items, int Total)> GetAllPagedAsync(int page, int pageSize)
        {
            var query = _dbSet
                .Include(e => e.Category)
                .Include(e => e.Organizer).ThenInclude(o => o.User)
                .OrderByDescending(e => e.CreatedAt);

            var total = await query.CountAsync();
            var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
            return (items, total);
        }

        public async Task<(IEnumerable<Event> Items, int Total)> GetPendingPagedAsync(int page, int pageSize)
        {
            var query = _dbSet
                .Include(e => e.Category)
                .Include(e => e.Organizer).ThenInclude(o => o.User)
                .Where(e => e.Status == EventStatus.PendingApproval)
                .OrderBy(e => e.CreatedAt);

            var total = await query.CountAsync();
            var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
            return (items, total);
        }

        public async Task<int> CountActiveAsync()
            => await _dbSet.CountAsync(e => e.Status == EventStatus.Approved && e.IsPublished);

        public async Task<int> CountPendingAsync()
            => await _dbSet.CountAsync(e => e.Status == EventStatus.PendingApproval);
    }
}
