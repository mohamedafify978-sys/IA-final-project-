using Eventra.Data.Interface;
using Eventra.DTOs;
using Eventra.DTOs.Event;
using Eventra.Models;
using Eventra.Services.Interfaces;

namespace Eventra.Services.Implementations
{
    public class FavoriteService : IFavoriteService
    {
        private readonly IFavoriteRepository  _favorites;
        private readonly IEventrapository     _events;
        private readonly INotificationService _notif;

        public FavoriteService(
            IFavoriteRepository  favorites,
            IEventrapository     events,
            INotificationService notif)
        {
            _favorites = favorites;
            _events    = events;
            _notif     = notif;
        }

        public async Task<ServiceResult<Favorite>> AddAsync(Guid eventId, Guid participantId)
        {
            if (await _favorites.ExistsByParticipantAndEventAsync(participantId, eventId))
                return ServiceResult<Favorite>.Fail("Already in favorites.");

            var ev = await _events.GetByIdWithOrganizerAsync(eventId);
            if (ev == null) return ServiceResult<Favorite>.Fail("Event not found.");

            var fav = new Favorite { ParticipantId = participantId, EventId = eventId };
            await _favorites.AddAsync(fav);

            await _notif.SendNotificationAsync(participantId, "Added to Favorites",
                $"You've saved '{ev.Title}' to your favorites list.", NotificationType.Information, ev.EventId);

            await _notif.SendNotificationAsync(ev.OrganizerId, "New Fan!",
                $"Someone added your event '{ev.Title}' to their favorites.", NotificationType.Information, ev.EventId);

            return ServiceResult<Favorite>.Ok(fav);
        }

        public async Task<ServiceResult> RemoveAsync(Guid eventId, Guid participantId)
        {
            var fav = await _favorites.FindByParticipantAndEventAsync(participantId, eventId);
            if (fav == null) return ServiceResult.Fail("Not in favorites.");
            await _favorites.DeleteAsync(fav.FavoriteId);
            return ServiceResult.Ok("Removed from favorites.");
        }

        public async Task<ServiceResult<List<EventrasponseDto>>> GetMyFavoritesAsync(Guid participantId)
        {
            var favs = await _favorites.GetWithEventsByParticipantAsync(participantId);
            var dtos = favs.Select(f => new EventrasponseDto
            {
                EventId          = f.Event.EventId,
                Title            = f.Event.Title,
                Location         = f.Event.Location,
                StartDate        = f.Event.StartDate,
                EndDate          = f.Event.EndDate,
                TicketPrice      = f.Event.TicketPrice,
                AvailableTickets = f.Event.AvailableTickets,
                Status           = f.Event.Status.ToString(),
                ThumbnailUrl     = f.Event.ThumbnailUrl,
                CategoryName     = f.Event.Category?.Name ?? "",
                OrganizerName    = f.Event.Organizer?.OrganizationName ?? "",
            }).ToList();

            return ServiceResult<List<EventrasponseDto>>.Ok(dtos);
        }
    }
}
