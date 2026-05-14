using Eventra.DTOs;
using Eventra.DTOs.Review;

namespace Eventra.Services.Interfaces
{
    public interface IReviewService
    {
        Task<ServiceResult<ReviewResponseDto>> CreateAsync(CreateReviewDto dto, Guid participantId);
        Task<ServiceResult<ReviewResponseDto>> UpdateAsync(Guid reviewId, UpdateReviewDto dto, Guid participantId);
        Task<ServiceResult> DeleteAsync(Guid reviewId, Guid participantId);
        Task<ServiceResult<List<ReviewResponseDto>>> GetByEventAsync(Guid eventId);
    }
}
