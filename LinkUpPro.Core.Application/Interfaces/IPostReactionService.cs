using LinkUpPro.Core.Application.Common;
using LinkUpPro.Core.Domain.Entities;
using LinkUpPro.Core.Domain.Enums;

namespace LinkUpPro.Core.Application.Interfaces
{
    public interface IPostReactionService
    {
        Task<Result> ReactAsync(string userId, int postId, ReactionType reactionType);
        Task<Result> RemoveReactionAsync(string userId, int postId);
    }
}
