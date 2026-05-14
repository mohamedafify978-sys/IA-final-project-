namespace Eventra.DTOs.Review
{
    public class CreateReviewDto
    {
        public Guid EventId { get; set; }
        public byte Rating { get; set; }
        public string? Comment { get; set; }
    }
}
