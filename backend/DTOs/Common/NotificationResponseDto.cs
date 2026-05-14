using System;

namespace Eventra.DTOs.Common
{
    public class NotificationResponseDto
    {
        public Guid Id { get; set; }
        
        public required string Title { get; set; }
        public required string Message { get; set; }
        
        public string Type { get; set; } = string.Empty;
        
        public bool IsRead { get; set; }
        
        public Guid? RelatedId { get; set; } 
        
        public DateTime CreatedAt { get; set; }
    }
}