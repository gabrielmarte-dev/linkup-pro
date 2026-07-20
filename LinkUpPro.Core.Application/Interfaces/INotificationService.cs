using LinkUpPro.Core.Application.Common;
using LinkUpPro.Core.Application.DTOs.Notifications;
using LinkUpPro.Core.Domain.Entities;
using LinkUpPro.Core.Domain.Enums;

namespace LinkUpPro.Core.Application.Interfaces
{
    public interface INotificationService : IGenericService<NotificationDto, Notification, int>
    {
        Task<Result<List<NotificationDto>>> GetUserNotificationsAsync(string userId);
        Task<Result> MarkAllAsReadAsync(string userId);
        Task<Result> MarkAsReadAsync(int notificationId, string userId);
        Task<Result<int>> GetUnreadNotificationsCountAsync(string userId);
        Task CreateNotificationAsync(string recipientId, string actorId, NotificationActivityType activityType, int relatedPostId);
    }
}
