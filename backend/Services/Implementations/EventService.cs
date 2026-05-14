using Eventra.Data.Interface;
using Eventra.DTOs;
using Eventra.DTOs.Event;
using Eventra.Models;
using Eventra.Services.Interfaces;

namespace Eventra.Services.Implementations
{
    public class EventService : IEventService
    {
        private readonly IEventrapository      _events;
        private readonly IAttachmentRepository _attachments;
        private readonly ICategoryRepository   _categories;
        private readonly ITicketRepository     _tickets;
        private readonly IOrganizerRepository  _organizers;
        private readonly IFileUploadService    _files;
        private readonly INotificationService  _notif;

        public EventService(
            IEventrapository      events,
            IAttachmentRepository attachments,
            ICategoryRepository   categories,
            ITicketRepository     tickets,
            IOrganizerRepository  organizers,
            IFileUploadService    files,
            INotificationService  notif)
        {
            _events      = events;
            _attachments = attachments;
            _categories  = categories;
            _tickets     = tickets;
            _organizers  = organizers;
            _files       = files;
            _notif       = notif;
        }

        // ── Queries ────────────────────────────────────────────────────────────

        public async Task<ServiceResult<EventrasponseDto>> GetByIdAsync(Guid eventId)
        {
            var ev = await _events.GetByIdWithDetailsAsync(eventId);
            if (ev == null) return ServiceResult<EventrasponseDto>.Fail("Event not found.");
            return ServiceResult<EventrasponseDto>.Ok(MapToDto(ev));
        }

        public async Task<ServiceResult<PagedResult<EventrasponseDto>>> GetPublishedAsync(
            int page, int pageSize, Guid? categoryId, string? search, DateOnly? date = null, string? location = null)
        {
            var (items, total) = await _events.GetPublishedPagedAsync(page, pageSize, categoryId, search, date, location);
            return ServiceResult<PagedResult<EventrasponseDto>>.Ok(new PagedResult<EventrasponseDto>
            {
                Items      = items.Select(MapToDto).ToList(),
                TotalCount = total,
                Page       = page,
                PageSize   = pageSize,
            });
        }

        public async Task<ServiceResult<PagedResult<EventrasponseDto>>> GetMyEventsAsync(
            Guid organizerId, int page, int pageSize)
        {
            var (items, total) = await _events.GetByOrganizerPagedAsync(organizerId, page, pageSize);
            return ServiceResult<PagedResult<EventrasponseDto>>.Ok(new PagedResult<EventrasponseDto>
            {
                Items      = items.Select(MapToDto).ToList(),
                TotalCount = total,
                Page       = page,
                PageSize   = pageSize,
            });
        }

        // ── Commands ───────────────────────────────────────────────────────────

        public async Task<ServiceResult<EventrasponseDto>> CreateAsync(CreateEventDto dto, Guid organizerId)
        {
            var org = await _organizers.FindByUserIdWithUserAsync(organizerId);
            if (org == null)
                return ServiceResult<EventrasponseDto>.Fail("Organizer profile not found.");
            if (!org.IsApproved)
                return ServiceResult<EventrasponseDto>.Fail("Your organizer account must be approved by an admin before you can create events.");

            var ev = new Event
            {
                OrganizerId      = organizerId,
                CategoryId       = dto.CategoryId,
                Title            = dto.Title,
                Description      = dto.Description,
                Location         = dto.Location,
                VenueName        = dto.VenueName,
                StartDate        = dto.StartDate,
                EndDate          = dto.EndDate,
                MaxCapacity      = dto.MaxCapacity,
                AvailableTickets = dto.MaxCapacity,
                TicketPrice      = dto.TicketPrice,
                Status           = EventStatus.PendingApproval,
            };
            await _events.AddAsync(ev);

            await _notif.SendNotificationAsync(
                organizerId,
                "Event Submitted",
                $"Your event '{ev.Title}' has been submitted for approval. You will be notified once it's live.",
                NotificationType.Information,
                ev.EventId
            );

            return await GetByIdAsync(ev.EventId);
        }

        public async Task<ServiceResult<EventrasponseDto>> UpdateAsync(Guid eventId, UpdateEventDto dto, Guid organizerId)
        {
            var ev = await _events.GetByIdAndOrganizerAsync(eventId, organizerId);
            if (ev == null) return ServiceResult<EventrasponseDto>.Fail("Event not found.");

            if (dto.CategoryId.HasValue)  ev.CategoryId  = dto.CategoryId.Value;
            if (dto.Title       != null)  ev.Title       = dto.Title;
            if (dto.Description != null)  ev.Description = dto.Description;
            if (dto.Location    != null)  ev.Location    = dto.Location;
            if (dto.VenueName   != null)  ev.VenueName   = dto.VenueName;
            if (dto.StartDate.HasValue)   ev.StartDate   = dto.StartDate.Value;
            if (dto.EndDate.HasValue)     ev.EndDate     = dto.EndDate.Value;
            if (dto.MaxCapacity.HasValue) ev.MaxCapacity = dto.MaxCapacity.Value;
            if (dto.TicketPrice.HasValue) ev.TicketPrice = dto.TicketPrice.Value;
            ev.UpdatedAt = DateTime.UtcNow;

            bool wasApproved = ev.Status == EventStatus.Approved;
            if (wasApproved) { ev.Status = EventStatus.PendingApproval; ev.IsPublished = false; }

            await _events.UpdateAsync(ev);

            var notifMsg = wasApproved
                ? $"Your event '{ev.Title}' has been updated and re-submitted for admin approval."
                : $"Changes to your event '{ev.Title}' have been saved.";

            await _notif.SendNotificationAsync(organizerId, "Event Updated", notifMsg,
                NotificationType.Information, ev.EventId);

            var holderIds = await _tickets.GetHolderIdsByEventAsync(eventId);
            foreach (var pid in holderIds)
                await _notif.SendNotificationAsync(pid, "Event Updated",
                    $"The event '{ev.Title}' you have a ticket for has been updated by the organizer. Please check for any changes.",
                    NotificationType.Eventraminder, ev.EventId);

            return await GetByIdAsync(eventId);
        }

        public async Task<ServiceResult> DeleteAsync(Guid eventId, Guid organizerId)
        {
            var ev = await _events.GetByIdAndOrganizerAsync(eventId, organizerId);
            if (ev == null) return ServiceResult.Fail("Event not found.");
            await _events.DeleteAsync(eventId);
            return ServiceResult.Ok("Event deleted.");
        }

        public async Task<ServiceResult<string>> UploadThumbnailAsync(Guid eventId, IFormFile file, Guid organizerId)
        {
            var ev = await _events.GetByIdAndOrganizerAsync(eventId, organizerId);
            if (ev == null) return ServiceResult<string>.Fail("Event not found.");

            var url = await _files.UploadAsync(file, "thumbnails");
            ev.ThumbnailUrl = url;
            ev.UpdatedAt    = DateTime.UtcNow;
            await _events.UpdateAsync(ev);

            await _notif.SendNotificationAsync(organizerId, "Thumbnail Uploaded",
                "Your event thumbnail has been updated successfully.", NotificationType.Information, ev.EventId);

            return ServiceResult<string>.Ok(url);
        }

        public async Task<ServiceResult<AttachmentResponseDto>> UploadAttachmentAsync(
            Guid eventId, IFormFile file, Guid organizerId)
        {
            var ev = await _events.GetByIdAndOrganizerAsync(eventId, organizerId);
            if (ev == null) return ServiceResult<AttachmentResponseDto>.Fail("Event not found.");

            var url = await _files.UploadAsync(file, "attachments");
            var att = new Attachment
            {
                EventId               = eventId,
                UploadedByOrganizerId = organizerId,
                FileName              = file.FileName,
                FileUrl               = url,
                FileType              = file.ContentType,
                FileSizeKb            = (int)(file.Length / 1024),
            };
            await _attachments.AddAsync(att);

            return ServiceResult<AttachmentResponseDto>.Ok(new AttachmentResponseDto
            {
                AttachmentId = att.AttachmentId,
                FileName     = att.FileName,
                FileUrl      = att.FileUrl,
                FileType     = att.FileType,
                FileSizeKb   = att.FileSizeKb,
                UploadedAt   = att.UploadedAt,
            });
        }

        public async Task<ServiceResult> DeleteAttachmentAsync(Guid attachmentId, Guid organizerId)
        {
            var att = await _attachments.FindByIdAndOrganizerAsync(attachmentId, organizerId);
            if (att == null) return ServiceResult.Fail("Attachment not found.");
            await _files.DeleteAsync(att.FileUrl);
            await _attachments.DeleteAsync(attachmentId);
            return ServiceResult.Ok("Attachment deleted.");
        }

        public async Task<ServiceResult<AnalyticsDto>> GetAnalyticsAsync(Guid eventId, Guid organizerId)
        {
            var ev = await _events.GetWithTicketsAndReviewsAsync(eventId, organizerId);
            if (ev == null) return ServiceResult<AnalyticsDto>.Fail("Event not found.");

            var soldTickets = ev.Tickets.Where(t => t.Status != TicketStatus.Cancelled).ToList();
            var checkedIn   = soldTickets.Count(t => t.Status == TicketStatus.CheckedIn);
            var avgRating   = ev.Reviews.Any() ? ev.Reviews.Average(r => r.Rating) : 0;

            return ServiceResult<AnalyticsDto>.Ok(new AnalyticsDto
            {
                EventId          = ev.EventId,
                Title            = ev.Title,
                TotalTicketsSold = soldTickets.Count,
                TotalRevenue     = soldTickets.Sum(t => t.Price),
                AvailableTickets = ev.AvailableTickets,
                AverageRating    = Math.Round(avgRating, 2),
                TotalReviews     = ev.Reviews.Count,
                CheckInRate      = soldTickets.Count > 0
                    ? Math.Round((double)checkedIn / soldTickets.Count * 100, 2) : 0,
            });
        }

        public async Task<ServiceResult<List<CategoryResponseDto>>> GetCategoriesAsync()
        {
            var cats = await _categories.GetActiveCategoriesAsync();
            return ServiceResult<List<CategoryResponseDto>>.Ok(cats.Select(c => new CategoryResponseDto
            {
                CategoryId  = c.CategoryId,
                Name        = c.Name,
                Description = c.Description,
                IconUrl     = c.IconUrl,
            }).ToList());
        }

        // ── Mapper ─────────────────────────────────────────────────────────────

        private static EventrasponseDto MapToDto(Event e) => new()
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
            AverageRating    = e.Reviews != null && e.Reviews.Any()
                ? Math.Round(e.Reviews.Average(r => (double)r.Rating), 2) : 0,
            TotalReviews     = e.Reviews?.Count ?? 0,
            Attachments      = e.Attachments?.Select(a => new AttachmentResponseDto
            {
                AttachmentId = a.AttachmentId,
                FileName     = a.FileName,
                FileUrl      = a.FileUrl,
                FileType     = a.FileType,
                FileSizeKb   = a.FileSizeKb,
                UploadedAt   = a.UploadedAt,
            }).ToList() ?? new(),
        };
    }
}
