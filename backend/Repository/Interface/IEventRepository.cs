using Eventra.Models;

namespace Eventra.Data.Interface
{
    public interface IEventrapository : IGenericRepository<Event>
    {
        Task<Event?> GetByIdWithDetailsAsync(Guid eventId);
        Task<Event?> GetByIdAndOrganizerAsync(Guid eventId, Guid organizerId);
        Task<Event?> GetWithTicketsAndReviewsAsync(Guid eventId, Guid organizerId);
        Task<Event?> GetByIdWithOrganizerAsync(Guid eventId);
        Task<(IEnumerable<Event> Items, int Total)> GetPublishedPagedAsync(
            int page, int pageSize, Guid? categoryId, string? search, DateOnly? date, string? location);
        Task<(IEnumerable<Event> Items, int Total)> GetByOrganizerPagedAsync(Guid organizerId, int page, int pageSize);
        Task<(IEnumerable<Event> Items, int Total)> GetAllPagedAsync(int page, int pageSize);
        Task<(IEnumerable<Event> Items, int Total)> GetPendingPagedAsync(int page, int pageSize);
        Task<int> CountActiveAsync();
        Task<int> CountPendingAsync();
    }
}
