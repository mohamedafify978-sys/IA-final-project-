namespace Eventra.DTOs.Event
{
    public class AttachmentResponseDto
    {
        public Guid AttachmentId { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string FileUrl { get; set; } = string.Empty;
        public string FileType { get; set; } = string.Empty;
        public int FileSizeKb { get; set; }
        public DateTime UploadedAt { get; set; }
    }
}
