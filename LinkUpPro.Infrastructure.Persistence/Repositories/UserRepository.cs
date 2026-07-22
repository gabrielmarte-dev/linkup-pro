using LinkUpPro.Core.Domain.Entities;
using LinkUpPro.Core.Domain.Interfaces;
using LinkUpPro.Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace LinkUpPro.Infrastructure.Persistence.Repositories
{
    public class UserRepository : GenericRepository<User, string>, IUserRepository
    {
        public UserRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<User?> GetByUsernameAsync(string username)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.UserName == username);
        }

        public async Task<List<User>> GetActiveUsersSearchAsync(string excludeUserId, string? searchUsername = null)
        {
            var query = _context.Users
                .Where(u => u.Id != excludeUserId && u.IsActive);

            if (!string.IsNullOrEmpty(searchUsername))
            {
                var cleanSearch = searchUsername.Trim().ToLower();
                query = query.Where(u => u.UserName.ToLower().Contains(cleanSearch));
            }

            return await query.ToListAsync();
        }
    }
}
