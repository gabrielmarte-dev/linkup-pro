using LinkUpPro.Core.Application.DTOs.Friends;
using LinkUpPro.Core.Application.DTOs.Posts;

namespace LinkUpPro.Core.Application.ViewModels.Friends
{
    public class SearchFriendsViewModel
    {
        public string? SearchName { get; set; }
        public List<FriendDto> Friends { get; set; } = new();
        public int TotalFriendsCount { get; set; }
        public int AvailablePostsCount { get; set; }
        public List<PostDto> FriendsPosts { get; set; } = new();
    }
}
