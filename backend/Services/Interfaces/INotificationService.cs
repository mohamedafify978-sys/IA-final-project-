using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Eventra.Models;
using Eventra.DTOs.Common;
using Eventra.DTOs;

namespace Eventra.Services.Interfaces
{
    public interface INotificationService
    {
        Task<IEnumerable<NotificationResponseDto>> GetUserNotificationsAsync(Guid userId);
        Task SendNotificationAsync(Guid userId, string title, string message, NotificationType type, Guid? relatedId = null);
        Task MarkAsReadAsync(Guid notificationId);
        Task MarkAllAsReadAsync(Guid userId);
        Task<ServiceResult<int>> GetUnreadCountAsync(Guid userId);
        Task NotifyParticipantsOfUpdateAsync(Guid eventId, string eventTitle);

        // ── Real-time ticket count broadcast ──────────────────────────────────
        // Broadcasts the updated availableTickets count to ALL connected clients
        // for a given event. Called after every purchase or cancellation.
        Task BroadcastTicketUpdateAsync(Guid eventId, int availableTickets);
    }
}