using Eventra.Data.Interface;
using Eventra.DTOs;
using Eventra.DTOs.Review;
using Eventra.Models;
using Eventra.Services.Interfaces;

namespace Eventra.Services.Implementations
{
    public class ReviewService : IReviewService
    {
        private readonly IReviewRepository   _reviews;
        private readonly ITicketRepository   _tickets;
        private readonly INotificationService _notif;

        public ReviewService(
            IReviewRepository    reviews,
            ITicketRepository    tickets,
            INotificationService notif)
        {
            _reviews = reviews;
            _tickets = tickets;
            _notif   = notif;
        }

        public async Task<ServiceResult<ReviewResponseDto>> CreateAsync(CreateReviewDto dto, Guid participantId)
        {
            if (dto.Rating < 1 || dto.Rating > 5)
                return ServiceResult<ReviewResponseDto>.Fail("Rating must be between 1 and 5.");

            // Must have a valid ticket for this event
            var ticketsForParticipant = await _tickets.FindAsync(t =>
                t.ParticipantId == participantId &&
                t.EventId       == dto.EventId   &&
                t.Status        != TicketStatus.Cancelled);

            var ticket = ticketsForParticipant.FirstOrDefault();
            if (ticket == null)
                return ServiceResult<ReviewResponseDto>.Fail("You must have a valid ticket to review this event.");

            // Load the Event nav property for the ticket (needed for OrganizerId & Title)
            var ticketWithEvent = await _tickets.GetByIdWithEventAsync(ticket.TicketId, participantId);
            if (ticketWithEvent == null)
                return ServiceResult<ReviewResponseDto>.Fail("You must have a valid ticket to review this event.");

            if (await _reviews.ParticipantReviewedAsync(participantId, dto.EventId))
                return ServiceResult<ReviewResponseDto>.Fail("You already reviewed this event.");

            var review = new Review
            {
                EventId       = dto.EventId,
                ParticipantId = participantId,
                TicketId      = ticketWithEvent.TicketId,
                Rating        = dto.Rating,
                Comment       = dto.Comment,
                IsVerified    = true,
            };
            await _reviews.AddAsync(review);

            await _notif.SendNotificationAsync(
                ticketWithEvent.Event.OrganizerId,
                "New Event Review!",
                $"Someone left a {dto.Rating}-star review for '{ticketWithEvent.Event.Title}'.",
                NotificationType.NewReview,
                review.EventId
            );

            return await BuildResponseAsync(review);
        }

        public async Task<ServiceResult<ReviewResponseDto>> UpdateAsync(Guid reviewId, UpdateReviewDto dto, Guid participantId)
        {
            var review = await _reviews.FindByIdAndParticipantAsync(reviewId, participantId);
            if (review == null) return ServiceResult<ReviewResponseDto>.Fail("Review not found.");

            review.Rating    = dto.Rating;
            review.Comment   = dto.Comment;
            review.UpdatedAt = DateTime.UtcNow;
            await _reviews.UpdateAsync(review);
            return await BuildResponseAsync(review);
        }

        public async Task<ServiceResult> DeleteAsync(Guid reviewId, Guid participantId)
        {
            var review = await _reviews.FindByIdAndParticipantAsync(reviewId, participantId);
            if (review == null) return ServiceResult.Fail("Review not found.");
            await _reviews.DeleteAsync(reviewId);
            return ServiceResult.Ok("Review deleted.");
        }

        public async Task<ServiceResult<List<ReviewResponseDto>>> GetByEventAsync(Guid eventId)
        {
            var reviews = await _reviews.GetByEventWithDetailsAsync(eventId);
            var dtos = reviews.Select(r => new ReviewResponseDto
            {
                ReviewId        = r.ReviewId,
                EventId         = r.EventId,
                EventTitle      = r.Event.Title,
                ParticipantName = $"{r.Participant.User.FirstName} {r.Participant.User.LastName}",
                Rating          = r.Rating,
                Comment         = r.Comment,
                IsVerified      = r.IsVerified,
                CreatedAt       = r.CreatedAt,
            }).ToList();

            return ServiceResult<List<ReviewResponseDto>>.Ok(dtos);
        }

        // ── Helper ─────────────────────────────────────────────────────────────

        private async Task<ServiceResult<ReviewResponseDto>> BuildResponseAsync(Review review)
        {
            // Re-fetch with all navigations to build the DTO
            var reviews = await _reviews.GetByEventWithDetailsAsync(review.EventId);
            var full    = reviews.FirstOrDefault(r => r.ReviewId == review.ReviewId);

            if (full == null)
                return ServiceResult<ReviewResponseDto>.Fail("Failed to load review details.");

            return ServiceResult<ReviewResponseDto>.Ok(new ReviewResponseDto
            {
                ReviewId        = full.ReviewId,
                EventId         = full.EventId,
                EventTitle      = full.Event?.Title ?? "",
                ParticipantName = full.Participant != null
                    ? $"{full.Participant.User.FirstName} {full.Participant.User.LastName}" : "",
                Rating          = full.Rating,
                Comment         = full.Comment,
                IsVerified      = full.IsVerified,
                CreatedAt       = full.CreatedAt,
            });
        }
    }
}
