using LinkUpPro.Core.Domain.Entities;

namespace LinkUpPro.Core.Domain.Interfaces
{
    public interface IPostRepository : IGenericRepository<Post, int>
    {
        Task<List<Post>> GetFeedQueryAsync(string userId, string? searchContent = null, string? contentType = null, DateTime? dateFrom = null, DateTime? dateTo = null, string? editState = null);
        Task<List<Post>> GetFriendsFeedQueryAsync(string userId, List<string> friendIds, string? searchContent = null, string? friendId = null, string? contentType = null, DateTime? dateFrom = null, DateTime? dateTo = null, string? editState = null);
        Task<Post?> GetPostDetailsAsync(int postId);
    }
}
