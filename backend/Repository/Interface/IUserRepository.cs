using Eventra.Models;

namespace Eventra.Data.Interface
{
    public interface IUserRepository : IGenericRepository<User>
    {
        Task<bool> EmailExistsAsync(string email);
        Task<User?> FindByEmailAsync(string email);
        Task<(IEnumerable<User> Items, int Total)> GetPagedAsync(int page, int pageSize);
    }
}
