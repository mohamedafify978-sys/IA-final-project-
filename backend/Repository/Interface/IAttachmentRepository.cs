using Eventra.Models;

namespace Eventra.Data.Interface
{
    public interface IAttachmentRepository : IGenericRepository<Attachment>
    {
        Task<Attachment?> FindByIdAndOrganizerAsync(Guid attachmentId, Guid organizerId);
    }
}
