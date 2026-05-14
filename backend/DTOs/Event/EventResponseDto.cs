namespace Eventra.DTOs.Event
{
    public class EventrasponseDto
    {
        public Guid EventId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string Location { get; set; } = string.Empty;
        public string? VenueName { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int MaxCapacity { get; set; }
        public int AvailableTickets { get; set; }
        public decimal TicketPrice { get; set; }
        public string Status { get; set; } = string.Empty;
        public bool IsPublished { get; set; }
        public string? ThumbnailUrl { get; set; }
        public string? RejectionReason { get; set; }
        public DateTime CreatedAt { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public Guid CategoryId { get; set; }
        public string OrganizerName { get; set; } = string.Empty;
        public Guid OrganizerId { get; set; }
        public double AverageRating { get; set; }
        public int TotalReviews { get; set; }
        public List<AttachmentResponseDto> Attachments { get; set; } = new();
    }
}
