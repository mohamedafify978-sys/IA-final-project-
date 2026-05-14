using Eventra.DTOs;
using Eventra.DTOs.adminDtos;
using Eventra.DTOs.Event;

namespace Eventra.Services.Interfaces
{
    public interface IAdminService
    {
        Task<ServiceResult> ApproveOrganizerAsync(Guid organizerId, Guid adminId);
        Task<ServiceResult> RejectOrganizerAsync(Guid organizerId, Guid adminId, string reason);
        Task<ServiceResult> ApproveEventAsync(Guid eventId, Guid adminId);
        Task<ServiceResult> RejectEventAsync(Guid eventId, Guid adminId, string reason);
        Task<ServiceResult> BlockUserAsync(Guid userId, Guid adminId, string reason);
        Task<ServiceResult> UnblockUserAsync(Guid userId, Guid adminId);
        Task<ServiceResult> DeleteUserAsync(Guid userId, Guid adminId);
       
        Task<ServiceResult<ParticipantDetailsDto>> ViewParticipantDetailsAsync(Guid participantId);
        Task<ServiceResult<PagedResult<UserSummaryDto>>> GetAllUsersAsync(int page, int pageSize);
        Task<ServiceResult<PagedResult<EventrasponseDto>>> GetAllEventsAsync(int page, int pageSize);
        Task<ServiceResult<PagedResult<EventrasponseDto>>> GetPendingEventsAsync(int page, int pageSize);
        Task<ServiceResult<PagedResult<OrganizerDetailsDto>>> GetPendingOrganizersAsync(int page, int pageSize);
        Task<ServiceResult<OrganizerDetailsDto>> ViewOrganizerDetailsAsync(Guid organizerId);
        Task<ServiceResult<AdminStatsDto>> GetStatsAsync();
       }

    }