namespace Eventra.DTOs.Event
{
    public class AnalyticsDto
    {
        public Guid EventId { get; set; }
        public string Title { get; set; } = string.Empty;
        public int TotalTicketsSold { get; set; }
        public decimal TotalRevenue { get; set; }
        public int AvailableTickets { get; set; }
        public double AverageRating { get; set; }
        public int TotalReviews { get; set; }
        public double CheckInRate { get; set; }
    }
}
