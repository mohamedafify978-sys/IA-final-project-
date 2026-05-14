namespace Eventra.DTOs.Ticket
{
    public class TicketResponseDto
    {
        public Guid TicketId { get; set; }
        public Guid EventId { get; set; }
        public string EventTitle { get; set; } = string.Empty;
        public string EventLocation { get; set; } = string.Empty;
        public DateTime EventStartDate { get; set; }
        public string TicketType { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string QrCodeData { get; set; } = string.Empty;   // unique token
        public string? QrCodeImageUrl { get; set; }                   // base64 or URL
        public string Status { get; set; } = string.Empty;
        public DateTime PurchasedAt { get; set; }
        public DateTime? CheckedInAt { get; set; }
        public string? PaymentTransactionId { get; set; }
    }
}
