using Microsoft.AspNetCore.Mvc.ViewEngines;

namespace Eventra.Models
{
    public class Ticket
    {
        public Guid TicketId { get; set; } = Guid.NewGuid();
        public Guid EventId { get; set; }
        public Guid ParticipantId { get; set; }
        public TicketType TicketType { get; set; } = TicketType.General;
        public decimal Price { get; set; }
        public string QrCodeData { get; set; } = string.Empty;
        public string? QrCodeImageUrl { get; set; }
        public TicketStatus Status { get; set; } = TicketStatus.Active;
        public DateTime PurchasedAt { get; set; } = DateTime.UtcNow;
        public DateTime? CheckedInAt { get; set; }
        public string? PaymentTransactionId { get; set; }

        public Event Event { get; set; } = null!;
        public Participant Participant { get; set; } = null!;
        public Review? Review { get; set; }
    }
}
