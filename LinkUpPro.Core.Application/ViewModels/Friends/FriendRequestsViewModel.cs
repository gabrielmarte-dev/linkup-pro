using LinkUpPro.Core.Application.DTOs.Friends;

namespace LinkUpPro.Core.Application.ViewModels.Friends
{
    public class FriendRequestsViewModel
    {
        public List<FriendRequestDto> ReceivedRequests { get; set; } = new();
        public List<FriendRequestDto> SentRequests { get; set; } = new();
    }
}
