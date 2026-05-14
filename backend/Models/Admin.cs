namespace Eventra.Models
{
    public class Admin
    {
        public Guid UserId { get; set; }
        public int AdminLevel { get; set; } = 1;

        public User User { get; set; } = null!;
        public ICollection<Organizer> ApprovedOrganizers { get; set; } = new List<Organizer>();
    }

}
