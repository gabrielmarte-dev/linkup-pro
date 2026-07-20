using LinkUpPro.Core.Domain.Entities;
using LinkUpPro.Core.Domain.Enums;

namespace LinkUpPro.Core.Application.DTOs.Notifications
{
    public class NotificationDto
    {
        public int Id { get; set; }
        public string RecipientId { get; set; } = string.Empty;
        public string ActorId { get; set; } = string.Empty;
        public string ActorFirstName { get; set; } = string.Empty;
        public string ActorLastName { get; set; } = string.Empty;
        public string ActorUsername { get; set; } = string.Empty;
        public string ActorProfilePicturePath { get; set; } = string.Empty;

        public NotificationActivityType ActivityType { get; set; }
        public string Description { get; set; } = string.Empty;
        public int RelatedPostId { get; set; }
        public bool IsRead { get; set; }
        public DateTime CreatedAt { get; set; }

        public bool IsFriendWithCurrentUser { get; set; }
    }
}
