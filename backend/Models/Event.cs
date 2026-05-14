using Microsoft.AspNetCore.Mvc.ViewEngines;
using System.Net.Mail;
using System.Net.Sockets;

namespace Eventra.Models
{
    public class Event
    {
        public Guid EventId { get; set; } = Guid.NewGuid();
        public Guid OrganizerId { get; set; }
        public Guid CategoryId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string Location { get; set; } = string.Empty;
        public string? VenueName { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int MaxCapacity { get; set; }
        public int AvailableTickets { get; set; }
        public decimal TicketPrice { get; set; } = 0;
        public EventStatus Status { get; set; } = EventStatus.Draft;
        public bool IsPublished { get; set; } = false;
        public string? ThumbnailUrl { get; set; }
        public string? RejectionReason { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public Organizer Organizer { get; set; } = null!;
        public Category Category { get; set; } = null!;
        public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
        public ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();
        public ICollection<Attachment> Attachments { get; set; } = new List<Attachment>();
    }
}
