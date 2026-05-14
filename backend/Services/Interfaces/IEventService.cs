using Eventra.DTOs;
using Eventra.DTOs.Event;

namespace Eventra.Services.Interfaces
{
    public interface IEventService
    {
        Task<ServiceResult<EventrasponseDto>> GetByIdAsync(Guid eventId);
        Task<ServiceResult<PagedResult<EventrasponseDto>>> GetPublishedAsync(int page, int pageSize, Guid? categoryId, string? search, DateOnly? date = null, string? location = null);
        Task<ServiceResult<PagedResult<EventrasponseDto>>> GetMyEventsAsync(Guid organizerId, int page, int pageSize);
        Task<ServiceResult<EventrasponseDto>> CreateAsync(CreateEventDto dto, Guid organizerId);
        Task<ServiceResult<EventrasponseDto>> UpdateAsync(Guid eventId, UpdateEventDto dto, Guid organizerId);
        Task<ServiceResult> DeleteAsync(Guid eventId, Guid organizerId);
        Task<ServiceResult<string>> UploadThumbnailAsync(Guid eventId, IFormFile file, Guid organizerId);
        Task<ServiceResult<AttachmentResponseDto>> UploadAttachmentAsync(Guid eventId, IFormFile file, Guid organizerId);
        Task<ServiceResult> DeleteAttachmentAsync(Guid attachmentId, Guid organizerId);
        Task<ServiceResult<AnalyticsDto>> GetAnalyticsAsync(Guid eventId, Guid organizerId);
        Task<ServiceResult<List<CategoryResponseDto>>> GetCategoriesAsync();
    }
}
