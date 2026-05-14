namespace Eventra.Models
{
    public class Favorite
    {
        public Guid FavoriteId { get; set; } = Guid.NewGuid();
        public Guid ParticipantId { get; set; }
        public Guid EventId { get; set; }
        public DateTime AddedAt { get; set; } = DateTime.UtcNow;

        public Participant Participant { get; set; } = null!;
        public Event Event { get; set; } = null!;
    }
}
