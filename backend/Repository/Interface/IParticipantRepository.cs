using Eventra.Models;

namespace Eventra.Data.Interface
{
    public interface IParticipantRepository : IGenericRepository<Participant>
    {
        Task<Participant?> FindByUserIdWithUserAndTicketsAsync(Guid userId);
    }
}
