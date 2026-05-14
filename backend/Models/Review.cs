namespace Eventra.Models
{
    public class Review
    {
        public Guid ReviewId { get; set; } = Guid.NewGuid();
        public Guid EventId { get; set; }
        public Guid ParticipantId { get; set; }
        public Guid TicketId { get; set; }
        public byte Rating { get; set; }
        public string? Comment { get; set; }
        public bool IsVerified { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public Event Event { get; set; } = null!;
        public Participant Participant { get; set; } = null!;
        public Ticket Ticket { get; set; } = null!;
    }
}
