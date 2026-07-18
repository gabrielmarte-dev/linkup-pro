using LinkUpPro.Core.Domain.Enums;

namespace LinkUpPro.Core.Domain.Entities
{
    public class PostReaction
    {
        public int PostId { get; set; }
        public string UserId { get; set; } = string.Empty;
        public ReactionType ReactionType { get; set; }
        public DateTime CreatedAt { get; set; }

        // Navigation properties
        public Post Post { get; set; } = null!;
        public User User { get; set; } = null!;
    }
}