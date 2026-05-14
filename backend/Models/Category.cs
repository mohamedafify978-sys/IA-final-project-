using Microsoft.Extensions.Logging;

namespace Eventra.Models
{
    public class Category
    {
        public Guid CategoryId { get; set; } = Guid.NewGuid();
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }//------------------------------------
        public string? IconUrl { get; set; }
        public bool IsActive { get; set; } = true;//---------------------------

        public ICollection<Event> Events { get; set; } = new List<Event>();
    }
}
