using LinkUpPro.Core.Domain.Entities;

namespace LinkUpPro.Core.Domain.Interfaces
{
    public interface ICommentRepository : IGenericRepository<Comment, int>
    {
        Task<List<Comment>> GetCommentsForPostAsync(int postId);
        Task<int> GetRepliesCountAsync(int commentId);
    }
}
