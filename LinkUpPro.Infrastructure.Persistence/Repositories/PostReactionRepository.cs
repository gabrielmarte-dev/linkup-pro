using LinkUpPro.Core.Domain.Entities;
using LinkUpPro.Core.Domain.Interfaces;
using LinkUpPro.Core.Domain.Enums;
using LinkUpPro.Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace LinkUpPro.Infrastructure.Persistence.Repositories
{
    public class PostReactionRepository : GenericRepository<PostReaction, string>, IPostReactionRepository
    {
        public PostReactionRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<PostReaction?> GetByKeysAsync(int postId, string userId)
        {
            return await _context.PostReactions
                .FirstOrDefaultAsync(r => r.PostId == postId && r.UserId == userId);
        }

        public async Task<int> GetLikesCountAsync(int postId)
        {
            return await _context.PostReactions
                .CountAsync(r => r.PostId == postId && r.ReactionType == ReactionType.Like);
        }

        public async Task<int> GetDislikesCountAsync(int postId)
        {
            return await _context.PostReactions
                .CountAsync(r => r.PostId == postId && r.ReactionType == ReactionType.Dislike);
        }

        public override async Task UpdateAsync(PostReaction entity, string id)
        {
            var entry = await GetByKeysAsync(entity.PostId, entity.UserId);
            if (entry != null)
            {
                _context.Entry(entry).CurrentValues.SetValues(entity);
                await _context.SaveChangesAsync();
            }
        }
    }
}
