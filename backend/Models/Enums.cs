namespace Eventra.Models
{
    public enum UserRole { Admin, Organizer, Participant }
    public enum EventStatus { Draft, PendingApproval, Approved, Rejected, Cancelled, Completed }
    public enum TicketType { General, VIP, EarlyBird }
    public enum TicketStatus { Active, CheckedIn, Cancelled, Expired }
    public enum NotificationType { TicketPurchased, EventApproved, Eventrajected, OrganizerApproved, Eventraminder, NewReview , Information }
}
