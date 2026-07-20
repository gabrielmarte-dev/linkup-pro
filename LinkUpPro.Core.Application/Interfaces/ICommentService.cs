using LinkUpPro.Core.Application.Common;
using LinkUpPro.Core.Application.DTOs.Posts;
using LinkUpPro.Core.Domain.Entities;

namespace LinkUpPro.Core.Application.Interfaces
{
    public interface ICommentService : IGenericService<CommentDto, Comment, int>
    {
        Task<Result<CommentDto>> AddCommentAsync(string userId, int postId, string content, int? parentCommentId = null);
        Task<Result> UpdateCommentAsync(int commentId, string userId, string content);
        Task<Result> DeleteCommentAsync(int commentId, string userId);
        Task<Result<List<CommentDto>>> GetCommentsForPostAsync(int postId, string userId);
    }
}
