using Microsoft.Extensions.Logging;
using System.Net.Mail;

namespace Eventra.Models
{
    public class Organizer
    {
        public Guid UserId { get; set; }
        public string OrganizationName { get; set; } = string.Empty;
        public string? Bio { get; set; }
        public string? WebsiteUrl { get; set; }//------------------------------------
        public string? BankAccountInfo { get; set; }//--------------------------------
        public bool IsApproved { get; set; } = false;
        public DateTime? ApprovedAt { get; set; }
        public Guid? ApprovedByAdminId { get; set; }

        public User User { get; set; } = null!;
        public Admin? ApprovedBy { get; set; }
        public ICollection<Event> Events { get; set; } = new List<Event>();
        public ICollection<Attachment> Attachments { get; set; } = new List<Attachment>();
    }
}
