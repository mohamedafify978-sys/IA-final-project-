namespace Eventra.Models
{
    public class Attachment
    {
        public Guid AttachmentId { get; set; } = Guid.NewGuid();
        public Guid EventId { get; set; }
        public Guid UploadedByOrganizerId { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string FileUrl { get; set; } = string.Empty;
        public string FileType { get; set; } = string.Empty;
        public int FileSizeKb { get; set; }
        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;

        public Event Event { get; set; } = null!;
        public Organizer Organizer { get; set; } = null!;
    }
}
