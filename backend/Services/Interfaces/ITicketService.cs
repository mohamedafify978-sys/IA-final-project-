using Eventra.DTOs;
using Eventra.DTOs.Ticket;

namespace Eventra.Services.Interfaces
{
    public interface ITicketService
    {
        Task<ServiceResult<TicketResponseDto>> PurchaseAsync(PurchaseTicketDto dto, Guid participantId);
        Task<ServiceResult<List<TicketResponseDto>>> GetMyTicketsAsync(Guid participantId);
        Task<ServiceResult<TicketResponseDto>> GetByIdAsync(Guid ticketId, Guid participantId);
        Task<ServiceResult> CancelAsync(Guid ticketId, Guid participantId);
        Task<ServiceResult<TicketResponseDto>> ValidateQrAsync(string qrCode, Guid organizerId);
    }
}
