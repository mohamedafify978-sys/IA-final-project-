using Microsoft.EntityFrameworkCore;
using Eventra.Data.Interface;
using Eventra.Models;

namespace Eventra.Data.Implementation
{
    public class UserRepository : GenericRepository<User>, IUserRepository
    {
        public UserRepository(AppDbContext context) : base(context) { }

        public async Task<bool> EmailExistsAsync(string email)
            => await _dbSet.AnyAsync(u => u.Email == email);

        public async Task<User?> FindByEmailAsync(string email)
            => await _dbSet.FirstOrDefaultAsync(u => u.Email == email);

        public async Task<(IEnumerable<User> Items, int Total)> GetPagedAsync(int page, int pageSize)
        {
            var query = _dbSet.OrderByDescending(u => u.CreatedAt);
            var total = await query.CountAsync();
            var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
            return (items, total);
        }
    }
}
