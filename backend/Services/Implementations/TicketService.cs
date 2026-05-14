using Eventra.Data.Interface;
using Eventra.DTOs;
using Eventra.DTOs.Ticket;
using Eventra.Models;
using Eventra.Services.Interfaces;
using Eventra.DTOs.Common;

namespace Eventra.Services.Implementations
{
    public class TicketService : ITicketService
    {
        private readonly ITicketRepository    _tickets;
        private readonly IEventrapository     _events;
        private readonly INotificationService _notif;

        public TicketService(
            ITicketRepository    tickets,
            IEventrapository     events,
            INotificationService notif)
        {
            _tickets = tickets;
            _events  = events;
            _notif   = notif;
        }

        public async Task<ServiceResult<TicketResponseDto>> PurchaseAsync(PurchaseTicketDto dto, Guid participantId)
        {
            var ev = await _events.GetByIdAsync(dto.EventId);
            if (ev == null)                          return ServiceResult<TicketResponseDto>.Fail("Event not found.");
            if (ev.Status != EventStatus.Approved)   return ServiceResult<TicketResponseDto>.Fail("Event is not available.");
            if (ev.AvailableTickets <= 0)            return ServiceResult<TicketResponseDto>.Fail("No tickets available.");

            if (!Enum.TryParse<TicketType>(dto.TicketType, out var ticketType))
                return ServiceResult<TicketResponseDto>.Fail("Invalid ticket type.");

            var ticket = new Ticket
            {
                EventId              = dto.EventId,
                ParticipantId        = participantId,
                TicketType           = ticketType,
                Price                = ev.TicketPrice,
                QrCodeData           = Guid.NewGuid().ToString("N").ToUpper(),
                Status               = TicketStatus.Active,
                PaymentTransactionId = Guid.NewGuid().ToString("N"),
            };

            ev.AvailableTickets--;
            await _events.UpdateAsync(ev);
            await _tickets.AddAsync(ticket);

            await _notif.SendNotificationAsync(participantId, "Ticket Confirmed!",
                $"You have successfully purchased a ticket for '{ev.Title}'.",
                NotificationType.TicketPurchased, ticket.TicketId);

            await _notif.SendNotificationAsync(ev.OrganizerId, "New Ticket Sale!",
                $"A new ticket has been sold for your event '{ev.Title}'.",
                NotificationType.Information, ev.EventId);

            await _notif.BroadcastTicketUpdateAsync(ev.EventId, ev.AvailableTickets);

            return ServiceResult<TicketResponseDto>.Ok(MapToDto(ticket, ev));
        }

        public async Task<ServiceResult<List<TicketResponseDto>>> GetMyTicketsAsync(Guid participantId)
        {
            var tickets = await _tickets.GetByParticipantWithEventAsync(participantId);
            return ServiceResult<List<TicketResponseDto>>.Ok(
                tickets.Select(t => MapToDto(t, t.Event)).ToList());
        }

        public async Task<ServiceResult<TicketResponseDto>> GetByIdAsync(Guid ticketId, Guid participantId)
        {
            var ticket = await _tickets.GetByIdWithEventAsync(ticketId, participantId);
            if (ticket == null) return ServiceResult<TicketResponseDto>.Fail("Ticket not found.");
            return ServiceResult<TicketResponseDto>.Ok(MapToDto(ticket, ticket.Event));
        }

        public async Task<ServiceResult> CancelAsync(Guid ticketId, Guid participantId)
        {
            var ticket = await _tickets.GetByIdWithEventAsync(ticketId, participantId);
            if (ticket == null)                          return ServiceResult.Fail("Ticket not found.");
            if (ticket.Status != TicketStatus.Active)    return ServiceResult.Fail("Ticket cannot be cancelled.");

            ticket.Status = TicketStatus.Cancelled;
            ticket.Event.AvailableTickets++;
            await _events.UpdateAsync(ticket.Event);
            await _tickets.UpdateAsync(ticket);

            await _notif.SendNotificationAsync(participantId, "Ticket Cancelled",
                $"Your ticket for '{ticket.Event.Title}' has been cancelled and refunded.",
                NotificationType.Information);

            await _notif.BroadcastTicketUpdateAsync(ticket.Event.EventId, ticket.Event.AvailableTickets);

            return ServiceResult.Ok("Ticket cancelled.");
        }

        public async Task<ServiceResult<TicketResponseDto>> ValidateQrAsync(string qrCode, Guid organizerId)
        {
            var ticket = await _tickets.GetByQrCodeAsync(qrCode);
            if (ticket == null)                              return ServiceResult<TicketResponseDto>.Fail("Invalid QR code.");
            if (ticket.Event.OrganizerId != organizerId)     return ServiceResult<TicketResponseDto>.Fail("Unauthorized.");
            if (ticket.Status != TicketStatus.Active)        return ServiceResult<TicketResponseDto>.Fail($"Ticket is {ticket.Status}.");

            ticket.Status      = TicketStatus.CheckedIn;
            ticket.CheckedInAt = DateTime.UtcNow;
            await _tickets.UpdateAsync(ticket);

            await _notif.SendNotificationAsync(ticket.ParticipantId, "Welcome to the Event!",
                $"You have been successfully checked into '{ticket.Event.Title}'. Enjoy!",
                NotificationType.Information);

            return ServiceResult<TicketResponseDto>.Ok(MapToDto(ticket, ticket.Event));
        }

        private static TicketResponseDto MapToDto(Ticket t, Event ev) => new()
        {
            TicketId             = t.TicketId,
            EventId              = t.EventId,
            EventTitle           = ev.Title,
            EventLocation        = ev.Location,
            EventStartDate       = ev.StartDate,
            TicketType           = t.TicketType.ToString(),
            Price                = t.Price,
            QrCodeData           = t.QrCodeData,
            QrCodeImageUrl       = t.QrCodeImageUrl,
            Status               = t.Status.ToString(),
            PurchasedAt          = t.PurchasedAt,
            CheckedInAt          = t.CheckedInAt,
            PaymentTransactionId = t.PaymentTransactionId,
        };
    }
}