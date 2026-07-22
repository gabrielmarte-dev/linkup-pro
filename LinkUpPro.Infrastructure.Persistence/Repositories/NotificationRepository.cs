using LinkUpPro.Core.Domain.Entities;
using LinkUpPro.Core.Domain.Interfaces;
using LinkUpPro.Core.Domain.Enums;
using LinkUpPro.Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace LinkUpPro.Infrastructure.Persistence.Repositories
{
    public class NotificationRepository : GenericRepository<Notification, int>, INotificationRepository
    {
        public NotificationRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<List<Notification>> GetUserNotificationsAsync(string userId)
        {
            return await _context.Notifications
                .Include(n => n.Actor)
                .Include(n => n.RelatedPost)
                .Where(n => n.RecipientId == userId)
                .OrderByDescending(n => n.CreatedAt)
                .ToListAsync();
        }

        public async Task MarkAllAsReadAsync(string userId)
        {
            await _context.Notifications
                .Where(n => n.RecipientId == userId && !n.IsRead)
                .ExecuteUpdateAsync(s => s.SetProperty(n => n.IsRead, true));
        }

        public async Task<Notification?> GetPendingReactionNotificationAsync(string recipientId, string actorId, int postId)
        {
            return await _context.Notifications
                .FirstOrDefaultAsync(n => n.RecipientId == recipientId && 
                                          n.ActorId == actorId && 
                                          n.RelatedPostId == postId && 
                                          n.ActivityType == NotificationActivityType.Reaction && 
                                          !n.IsRead);
        }
    }
}
