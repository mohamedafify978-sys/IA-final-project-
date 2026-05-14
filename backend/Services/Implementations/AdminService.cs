using Eventra.Data.Interface;
using Eventra.DTOs;
using Eventra.DTOs.adminDtos;
using Eventra.DTOs.Event;
using Eventra.Models;
using Eventra.Services.Interfaces;

namespace Eventra.Services.Implementations
{
    public class AdminService : IAdminService
    {
        private readonly IUserRepository        _users;
        private readonly IOrganizerRepository   _organizers;
        private readonly IParticipantRepository _participants;
        private readonly IEventrapository       _events;
        private readonly ITicketRepository      _tickets;
        private readonly INotificationService   _notif;

        public AdminService(
            IUserRepository        users,
            IOrganizerRepository   organizers,
            IParticipantRepository participants,
            IEventrapository       events,
            ITicketRepository      tickets,
            INotificationService   notif)
        {
            _users        = users;
            _organizers   = organizers;
            _participants = participants;
            _events       = events;
            _tickets      = tickets;
            _notif        = notif;
        }

        // ── Organizer actions ─────────────────────────────────────────────────

        public async Task<ServiceResult> ApproveOrganizerAsync(Guid organizerId, Guid adminId)
        {
            var org = await _organizers.FindByUserIdWithUserAsync(organizerId);
            if (org == null)    return ServiceResult.Fail("Organizer not found.");
            if (org.IsApproved) return ServiceResult.Fail("Already approved.");

            org.IsApproved        = true;
            org.ApprovedAt        = DateTime.UtcNow;
            org.ApprovedByAdminId = adminId;
            await _organizers.UpdateAsync(org);

            await _notif.SendNotificationAsync(
                organizerId, "Account Approved",
                "Your organizer account has been approved. You can now create events.",
                NotificationType.OrganizerApproved, organizerId);

            return ServiceResult.Ok("Organizer approved successfully.");
        }

        public async Task<ServiceResult> RejectOrganizerAsync(Guid organizerId, Guid adminId, string reason)
        {
            var org = await _organizers.FindByUserIdWithUserAsync(organizerId);
            if (org == null) return ServiceResult.Fail("Organizer not found.");

            org.IsApproved = false;
            await _organizers.UpdateAsync(org);

            await _notif.SendNotificationAsync(
                organizerId, "Account Rejected",
                $"Your organizer account application was rejected. Reason: {reason}",
                NotificationType.Information, organizerId);

            return ServiceResult.Ok("Organizer rejected.");
        }

        // ── Event actions ─────────────────────────────────────────────────────

        public async Task<ServiceResult> ApproveEventAsync(Guid eventId, Guid adminId)
        {
            var ev = await _events.GetByIdWithOrganizerAsync(eventId);
            if (ev == null) return ServiceResult.Fail("Event not found.");
            if (ev.Status != EventStatus.PendingApproval) return ServiceResult.Fail("Event is not pending approval.");

            ev.Status      = EventStatus.Approved;
            ev.IsPublished = true;
            ev.UpdatedAt   = DateTime.UtcNow;
            await _events.UpdateAsync(ev);

            await _notif.SendNotificationAsync(
                ev.OrganizerId, "Event Approved!",
                $"Your event '{ev.Title}' has been approved and is now live for ticket sales.",
                NotificationType.EventApproved, eventId);

            return ServiceResult.Ok("Event approved.");
        }

        public async Task<ServiceResult> RejectEventAsync(Guid eventId, Guid adminId, string reason)
        {
            var ev = await _events.GetByIdAsync(eventId);
            if (ev == null) return ServiceResult.Fail("Event not found.");

            ev.Status          = EventStatus.Rejected;
            ev.RejectionReason = reason;
            ev.IsPublished     = false;
            ev.UpdatedAt       = DateTime.UtcNow;
            await _events.UpdateAsync(ev);

            await _notif.SendNotificationAsync(
                ev.OrganizerId, "Event Rejected",
                $"Your event '{ev.Title}' was rejected. Reason: {reason}",
                NotificationType.Eventrajected, eventId);

            return ServiceResult.Ok("Event rejected.");
        }

        // ── User actions ──────────────────────────────────────────────────────

        public async Task<ServiceResult> BlockUserAsync(Guid userId, Guid adminId, string reason)
        {
            var user = await _users.GetByIdAsync(userId);
            if (user == null)      return ServiceResult.Fail("User not found.");
            if (user.IsBlocked)    return ServiceResult.Fail("User is already blocked.");

            user.IsBlocked     = true;
            user.BlockedAt     = DateTime.UtcNow;
            user.BlockedReason = reason;
            await _users.UpdateAsync(user);

            await _notif.SendNotificationAsync(
                userId, "Account Blocked",
                $"Your account has been blocked. Reason: {reason}",
                NotificationType.Information, userId);

            return ServiceResult.Ok("User blocked.");
        }

        public async Task<ServiceResult> UnblockUserAsync(Guid userId, Guid adminId)
        {
            var user = await _users.GetByIdAsync(userId);
            if (user == null)       return ServiceResult.Fail("User not found.");
            if (!user.IsBlocked)    return ServiceResult.Fail("User is not blocked.");

            user.IsBlocked     = false;
            user.BlockedAt     = null;
            user.BlockedReason = null;
            await _users.UpdateAsync(user);

            await _notif.SendNotificationAsync(
                userId, "Account Unblocked",
                "Your account has been unblocked. You can now access the platform.",
                NotificationType.Information, userId);

            return ServiceResult.Ok("User unblocked.");
        }

        public async Task<ServiceResult> DeleteUserAsync(Guid userId, Guid adminId)
        {
            var user = await _users.GetByIdAsync(userId);
            if (user == null) return ServiceResult.Fail("User not found.");
            if (user.Role == UserRole.Admin) return ServiceResult.Fail("Cannot delete an Admin.");
            await _users.DeleteAsync(userId);
            return ServiceResult.Ok("User deleted.");
        }

        // ── Views ─────────────────────────────────────────────────────────────

        public async Task<ServiceResult<OrganizerDetailsDto>> ViewOrganizerDetailsAsync(Guid organizerId)
        {
            var org = await _organizers.FindByUserIdWithUserAndEventsAsync(organizerId);
            if (org == null) return ServiceResult<OrganizerDetailsDto>.Fail("Organizer not found.");

            return ServiceResult<OrganizerDetailsDto>.Ok(new OrganizerDetailsDto
            {
                UserId           = org.UserId,
                Email            = org.User.Email,
                FullName         = $"{org.User.FirstName} {org.User.LastName}",
                OrganizationName = org.OrganizationName,
                Bio              = org.Bio,
                WebsiteUrl       = org.WebsiteUrl,
                IsApproved       = org.IsApproved,
                ApprovedAt       = org.ApprovedAt,
                IsBlocked        = org.User.IsBlocked,
                BlockedReason    = org.User.BlockedReason,
                TotalEvents      = org.Events.Count,
                CreatedAt        = org.User.CreatedAt,
            });
        }

        public async Task<ServiceResult<ParticipantDetailsDto>> ViewParticipantDetailsAsync(Guid participantId)
        {
            var p = await _participants.FindByUserIdWithUserAndTicketsAsync(participantId);
            if (p == null) return ServiceResult<ParticipantDetailsDto>.Fail("Participant not found.");

            return ServiceResult<ParticipantDetailsDto>.Ok(new ParticipantDetailsDto
            {
                UserId        = p.UserId,
                Email         = p.User.Email,
                FullName      = $"{p.User.FirstName} {p.User.LastName}",
                PhoneNumber   = p.User.PhoneNumber,
                DateOfBirth   = p.DateOfBirth,
                IsBlocked     = p.User.IsBlocked,
                BlockedReason = p.User.BlockedReason,
                TotalTickets  = p.Tickets.Count,
                CreatedAt     = p.User.CreatedAt,
            });
        }

        // ── Lists ─────────────────────────────────────────────────────────────

        public async Task<ServiceResult<PagedResult<UserSummaryDto>>> GetAllUsersAsync(int page, int pageSize)
        {
            var (users, total) = await _users.GetPagedAsync(page, pageSize);
            var userSummaries = users.Select(u => new UserSummaryDto
            {
                UserId    = u.UserId,
                Email     = u.Email,
                FullName  = $"{u.FirstName} {u.LastName}",
                Role      = u.Role.ToString(),
                IsActive  = u.IsActive,
                IsBlocked = u.IsBlocked,
                CreatedAt = u.CreatedAt,
            }).ToList();

            return ServiceResult<PagedResult<UserSummaryDto>>.Ok(new PagedResult<UserSummaryDto>
            {
                Items      = userSummaries,
                TotalCount = total,
                Page       = page,
                PageSize   = pageSize,
            });
        }

        public async Task<ServiceResult<PagedResult<EventrasponseDto>>> GetAllEventsAsync(int page, int pageSize)
        {
            var (items, total) = await _events.GetAllPagedAsync(page, pageSize);
            return ServiceResult<PagedResult<EventrasponseDto>>.Ok(new PagedResult<EventrasponseDto>
            {
                Items      = items.Select(MapEventToDto).ToList(),
                TotalCount = total,
                Page       = page,
                PageSize   = pageSize,
            });
        }

        public async Task<ServiceResult<PagedResult<EventrasponseDto>>> GetPendingEventsAsync(int page, int pageSize)
        {
            var (items, total) = await _events.GetPendingPagedAsync(page, pageSize);
            return ServiceResult<PagedResult<EventrasponseDto>>.Ok(new PagedResult<EventrasponseDto>
            {
                Items      = items.Select(MapEventToDto).ToList(),
                TotalCount = total,
                Page       = page,
                PageSize   = pageSize,
            });
        }

        public async Task<ServiceResult<PagedResult<OrganizerDetailsDto>>> GetPendingOrganizersAsync(int page, int pageSize)
        {
            var (items, total) = await _organizers.GetPendingPagedAsync(page, pageSize);
            return ServiceResult<PagedResult<OrganizerDetailsDto>>.Ok(new PagedResult<OrganizerDetailsDto>
            {
                Items = items.Select(o => new OrganizerDetailsDto
                {
                    UserId           = o.UserId,
                    Email            = o.User.Email,
                    FullName         = $"{o.User.FirstName} {o.User.LastName}",
                    OrganizationName = o.OrganizationName,
                    Bio              = o.Bio,
                    IsApproved       = o.IsApproved,
                    IsBlocked        = o.User.IsBlocked,
                    TotalEvents      = o.Events.Count,
                    CreatedAt        = o.User.CreatedAt,
                }).ToList(),
                TotalCount = total,
                Page       = page,
                PageSize   = pageSize,
            });
        }

        public async Task<ServiceResult<AdminStatsDto>> GetStatsAsync()
        {
            var totalUsers    = (await _users.GetAllAsync()).Count();
            var activeEvents  = await _events.CountActiveAsync();
            var pendingOrgs   = (await _organizers.FindAsync(o => !o.IsApproved)).Count();
            var pendingEvts   = await _events.CountPendingAsync();
            var totalRevenue  = await _tickets.SumTotalRevenueAsync();

            return ServiceResult<AdminStatsDto>.Ok(new AdminStatsDto
            {
                TotalUsers       = totalUsers,
                ActiveEvents     = activeEvents,
                PendingApprovals = pendingOrgs + pendingEvts,
                TotalRevenue     = totalRevenue,
            });
        }

        // ── Mapper ─────────────────────────────────────────────────────────────

        private static EventrasponseDto MapEventToDto(Event e) => new()
        {
            EventId          = e.EventId,
            Title            = e.Title,
            Description      = e.Description,
            Location         = e.Location,
            VenueName        = e.VenueName,
            StartDate        = e.StartDate,
            EndDate          = e.EndDate,
            MaxCapacity      = e.MaxCapacity,
            AvailableTickets = e.AvailableTickets,
            TicketPrice      = e.TicketPrice,
            Status           = e.Status.ToString(),
            IsPublished      = e.IsPublished,
            ThumbnailUrl     = e.ThumbnailUrl,
            RejectionReason  = e.RejectionReason,
            CreatedAt        = e.CreatedAt,
            CategoryName     = e.Category?.Name ?? "",
            CategoryId       = e.CategoryId,
            OrganizerName    = e.Organizer?.OrganizationName ?? "",
            OrganizerId      = e.OrganizerId,
        };
    }
}
