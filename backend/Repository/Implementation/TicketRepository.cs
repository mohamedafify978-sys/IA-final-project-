using Microsoft.EntityFrameworkCore;
using Eventra.Data.Interface;
using Eventra.Models;

namespace Eventra.Data.Implementation
{
    public class TicketRepository : GenericRepository<Ticket>, ITicketRepository
    {
        public TicketRepository(AppDbContext context) : base(context) { }

        public async Task<IEnumerable<Ticket>> GetByParticipantWithEventAsync(Guid participantId)
            => await _dbSet
                .Include(t => t.Event)
                .Where(t => t.ParticipantId == participantId)
                .OrderByDescending(t => t.PurchasedAt)
                .ToListAsync();

        public async Task<Ticket?> GetByIdWithEventAsync(Guid ticketId, Guid participantId)
            => await _dbSet
                .Include(t => t.Event)
                .FirstOrDefaultAsync(t => t.TicketId == ticketId && t.ParticipantId == participantId);

        public async Task<Ticket?> GetByQrCodeAsync(string qrCode)
            => await _dbSet
                .Include(t => t.Event)
                .FirstOrDefaultAsync(t => t.QrCodeData == qrCode);

        public async Task<IEnumerable<Guid>> GetHolderIdsByEventAsync(Guid eventId)
            => await _dbSet
                .Where(t => t.EventId == eventId && t.Status != TicketStatus.Cancelled)
                .Select(t => t.ParticipantId)
                .Distinct()
                .ToListAsync();

        public async Task<decimal> SumRevenueByEventAsync(Guid eventId)
            => await _dbSet
                .Where(t => t.EventId == eventId && t.Status != TicketStatus.Cancelled)
                .SumAsync(t => (decimal?)t.Price) ?? 0;

        public async Task<decimal> SumTotalRevenueAsync()
            => await _dbSet
                .Where(t => t.Status != TicketStatus.Cancelled)
                .SumAsync(t => (decimal?)t.Price) ?? 0;
    }
}
