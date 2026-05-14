using Microsoft.AspNetCore.Mvc.ViewEngines;
using System.Net.Sockets;

namespace Eventra.Models
{
    public class Participant
    {
        public Guid UserId { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? PreferredCategories { get; set; }

        public User User { get; set; } = null!;
        public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
        public ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();
    }
}
