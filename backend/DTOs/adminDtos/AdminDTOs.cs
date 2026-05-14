namespace Eventra.DTOs.adminDtos
{
    public class UserSummaryDto
    {
        public Guid UserId { get; set; }
        public string Email { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public bool IsBlocked { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class OrganizerDetailsDto
    {
        public Guid UserId { get; set; }
        public string Email { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string OrganizationName { get; set; } = string.Empty;
        public string? Bio { get; set; }
        public string? WebsiteUrl { get; set; }
        public bool IsApproved { get; set; }
        public DateTime? ApprovedAt { get; set; }
        public bool IsBlocked { get; set; }
        public string? BlockedReason { get; set; }
        public int TotalEvents { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class ParticipantDetailsDto
    {
        public Guid UserId { get; set; }
        public string Email { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public bool IsBlocked { get; set; }
        public string? BlockedReason { get; set; }
        public int TotalTickets { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class BlockUserDto
    {
        public string Reason { get; set; } = string.Empty;
    }

    public class AdminStatsDto
    {
        public int TotalUsers { get; set; }
        public int ActiveEvents { get; set; }
        public int PendingApprovals { get; set; }
        public decimal TotalRevenue { get; set; }
    }
}
