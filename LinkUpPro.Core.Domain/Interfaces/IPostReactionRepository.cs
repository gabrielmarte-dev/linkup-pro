using LinkUpPro.Core.Domain.Entities;

namespace LinkUpPro.Core.Domain.Interfaces
{
    public interface IPostReactionRepository : IGenericRepository<PostReaction, string>
    {
        Task<PostReaction?> GetByKeysAsync(int postId, string userId);
        Task<int> GetLikesCountAsync(int postId);
        Task<int> GetDislikesCountAsync(int postId);
    }
}
