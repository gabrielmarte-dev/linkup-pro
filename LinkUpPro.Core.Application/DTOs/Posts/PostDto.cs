using System;
using System.Collections.Generic;
using LinkUpPro.Core.Domain.Entities;
using LinkUpPro.Core.Domain.Enums;

namespace LinkUpPro.Core.Application.DTOs.Posts
{
    public class PostDto
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public string UserFirstName { get; set; } = string.Empty;
        public string UserLastName { get; set; } = string.Empty;
        public string UserUsername { get; set; } = string.Empty;
        public string UserProfilePicturePath { get; set; } = string.Empty;

        public string Content { get; set; } = string.Empty;
        public PostContentType ContentType { get; set; }
        public string? ImagePath { get; set; }
        public string? YouTubeVideoId { get; set; }
        public PostPrivacy Privacy { get; set; }
        public bool AllowComments { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public int LikesCount { get; set; }
        public int DislikesCount { get; set; }
        public ReactionType? CurrentUserReaction { get; set; }

        public List<CommentDto> Comments { get; set; } = new List<CommentDto>();
    }
}
