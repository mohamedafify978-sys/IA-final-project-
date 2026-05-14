namespace Eventra.DTOs.Event
{
    public class UpdateEventDto
    {
        public Guid? CategoryId { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public string? Location { get; set; }
        public string? VenueName { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int? MaxCapacity { get; set; }
        public decimal? TicketPrice { get; set; }
    }
}
