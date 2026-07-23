using LinkUpPro.Core.Domain.Entities;
using LinkUpPro.Core.Domain.Interfaces;
using LinkUpPro.Core.Domain.Enums;
using LinkUpPro.Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace LinkUpPro.Infrastructure.Persistence.Repositories
{
    public class PostRepository : GenericRepository<Post, int>, IPostRepository
    {
        public PostRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<List<Post>> GetFeedQueryAsync(
            string userId, 
            string? searchContent = null, 
            string? contentType = null, 
            DateTime? dateFrom = null, 
            DateTime? dateTo = null, 
            string? editState = null)
        {
            var query = _context.Posts
                .Include(p => p.User)
                .Where(p => p.UserId == userId && !p.IsDeleted);

            query = ApplyFilters(query, searchContent, contentType, dateFrom, dateTo, editState);

            return await query.OrderByDescending(p => p.CreatedAt).ToListAsync();
        }

        public async Task<List<Post>> GetFriendsFeedQueryAsync(
            string userId, 
            List<string> friendIds, 
            string? searchContent = null, 
            string? friendId = null, 
            string? contentType = null, 
            DateTime? dateFrom = null, 
            DateTime? dateTo = null, 
            string? editState = null)
        {
            var query = _context.Posts
                .Include(p => p.User)
                .Where(p => !p.IsDeleted && p.Privacy == PostPrivacy.FriendsOnly);

            // Filtrar por amigos especificos o por todos los amigos
            if (!string.IsNullOrEmpty(friendId))
            {
                query = query.Where(p => p.UserId == friendId);
            }
            else
            {
                query = query.Where(p => friendIds.Contains(p.UserId));
            }

            query = ApplyFilters(query, searchContent, contentType, dateFrom, dateTo, editState);

            return await query.OrderByDescending(p => p.CreatedAt).ToListAsync();
        }

        public async Task<Post?> GetPostDetailsAsync(int postId)
        {
            return await _context.Posts
                .Include(p => p.User)
                .Include(p => p.Reactions)
                .FirstOrDefaultAsync(p => p.Id == postId && !p.IsDeleted);
        }

        private IQueryable<Post> ApplyFilters(
            IQueryable<Post> query, 
            string? searchContent, 
            string? contentType, 
            DateTime? dateFrom, 
            DateTime? dateTo, 
            string? editState)
        {
            if (!string.IsNullOrEmpty(searchContent))
            {
                var cleanSearch = searchContent.Trim().ToLower();
                query = query.Where(p => p.Content.ToLower().Contains(cleanSearch));
            }

            if (!string.IsNullOrEmpty(contentType) && contentType != "All")
            {
                if (contentType == "Image")
                {
                    query = query.Where(p => p.ContentType == PostContentType.Image);
                }
                else if (contentType == "Video")
                {
                    query = query.Where(p => p.ContentType == PostContentType.Video);
                }
            }

            if (dateFrom.HasValue)
            {
                // Desde las 00:00:00 del dia especificado
                var fromUtc = dateFrom.Value.Date;
                query = query.Where(p => p.CreatedAt >= fromUtc);
            }

            if (dateTo.HasValue)
            {
                // Hasta las 23:59:59 del dia especificado
                var toUtc = dateTo.Value.Date.AddDays(1).AddTicks(-1);
                query = query.Where(p => p.CreatedAt <= toUtc);
            }

            if (!string.IsNullOrEmpty(editState) && editState != "All")
            {
                if (editState == "Edited")
                {
                    query = query.Where(p => p.UpdatedAt.HasValue);
                }
                else if (editState == "NotEdited")
                {
                    query = query.Where(p => !p.UpdatedAt.HasValue);
                }
            }

            return query;
        }
    }
}
