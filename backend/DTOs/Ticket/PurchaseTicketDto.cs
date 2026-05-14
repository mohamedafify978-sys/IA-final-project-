namespace Eventra.DTOs.Ticket
{
    public class PurchaseTicketDto
    {
        public Guid EventId { get; set; }
        public string TicketType { get; set; } = "General";
    }
}

namespace Eventra.DTOs.Ticket
{
    public class ScanDto
    {
        public string QrCode { get; set; } = string.Empty;
    }
}
