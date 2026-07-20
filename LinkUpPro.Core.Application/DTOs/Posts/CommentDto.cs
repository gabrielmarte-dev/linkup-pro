namespace LinkUpPro.Core.Application.DTOs.Posts
{
    public class CommentDto
    {
        public int Id { get; set; }
        public int PostId { get; set; }
        public string SenderId { get; set; } = string.Empty;
        public string SenderFirstName { get; set; } = string.Empty;
        public string SenderLastName { get; set; } = string.Empty;
        public string SenderUsername { get; set; } = string.Empty;
        public string SenderProfilePicturePath { get; set; } = string.Empty;

        public string Content { get; set; } = string.Empty;
        public int? ParentCommentId { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsEdited { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public List<CommentDto> Replies { get; set; } = new List<CommentDto>();
        public bool IsFriendWithCurrentUser { get; set; }
    }
}
