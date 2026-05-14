using Eventra.Models;

namespace Eventra.Data.Interface
{
    public interface ITicketRepository : IGenericRepository<Ticket>
    {
        Task<IEnumerable<Ticket>> GetByParticipantWithEventAsync(Guid participantId);
        Task<Ticket?> GetByIdWithEventAsync(Guid ticketId, Guid participantId);
        Task<Ticket?> GetByQrCodeAsync(string qrCode);
        Task<IEnumerable<Guid>> GetHolderIdsByEventAsync(Guid eventId);
        Task<decimal> SumRevenueByEventAsync(Guid eventId);
        Task<decimal> SumTotalRevenueAsync();
    }
}
