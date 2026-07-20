using LinkUpPro.Core.Application.DTOs.Friends;

namespace LinkUpPro.Core.Application.ViewModels.Friends
{
    public class SendRequestViewModel
    {
        public string? SearchUsername { get; set; }
        public string? SelectedUserId { get; set; }
        public List<FriendDto> EligibleUsers { get; set; } = new();
    }
}
