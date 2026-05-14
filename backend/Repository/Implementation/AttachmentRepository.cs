using Microsoft.EntityFrameworkCore;
using Eventra.Data.Interface;
using Eventra.Models;

namespace Eventra.Data.Implementation
{
    public class AttachmentRepository : GenericRepository<Attachment>, IAttachmentRepository
    {
        public AttachmentRepository(AppDbContext context) : base(context) { }

        public async Task<Attachment?> FindByIdAndOrganizerAsync(Guid attachmentId, Guid organizerId)
            => await _dbSet.FirstOrDefaultAsync(
                a => a.AttachmentId == attachmentId && a.UploadedByOrganizerId == organizerId);
    }
}
