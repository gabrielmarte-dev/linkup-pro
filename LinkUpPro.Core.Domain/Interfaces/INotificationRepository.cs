using LinkUpPro.Core.Domain.Entities;

namespace LinkUpPro.Core.Domain.Interfaces
{
    public interface INotificationRepository : IGenericRepository<Notification, int>
    {
        Task<List<Notification>> GetUserNotificationsAsync(string userId);
        Task MarkAllAsReadAsync(string userId);
        Task<Notification?> GetPendingReactionNotificationAsync(string recipientId, string actorId, int postId);
    }
}
