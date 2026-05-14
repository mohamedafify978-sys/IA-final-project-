using Eventra.Models;

namespace Eventra.Data.Interface
{
    public interface IOrganizerRepository : IGenericRepository<Organizer>
    {
        Task<Organizer?> FindByUserIdWithUserAsync(Guid userId);
        Task<Organizer?> FindByUserIdWithUserAndEventsAsync(Guid userId);
        Task<(IEnumerable<Organizer> Items, int Total)> GetPendingPagedAsync(int page, int pageSize);
    }
}
