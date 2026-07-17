using LinkUpPro.Core.Domain.Entities;

namespace LinkUpPro.Core.Domain.Interfaces
{
    public interface IUserRepository : IGenericRepository<User, string>
    {
        Task<User?> GetByUsernameAsync(string username);
        Task<List<User>> GetActiveUsersSearchAsync(string excludeUserId, string? searchUsername = null);
    }
}
