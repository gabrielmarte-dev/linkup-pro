using LinkUpPro.Core.Domain.Enums;

namespace LinkUpPro.Core.Domain.Entities
{
    public class Notification
    {
        public int Id { get; set; }
        public string RecipientId { get; set; } = string.Empty;
        public string ActorId { get; set; } = string.Empty;
        public NotificationActivityType ActivityType { get; set; }
        public string Description { get; set; } = string.Empty;
        public int RelatedPostId { get; set; }
        public bool IsRead { get; set; }
        public DateTime CreatedAt { get; set; }

        // Navigation properties
        public User Recipient { get; set; } = null!;
        public User Actor { get; set; } = null!;
        public Post RelatedPost { get; set; } = null!;
    }
}
