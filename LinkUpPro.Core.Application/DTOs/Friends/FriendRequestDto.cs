using LinkUpPro.Core.Domain.Enums;

namespace LinkUpPro.Core.Application.DTOs.Friends
{
    public class FriendRequestDto
    {
        public int Id { get; set; }
        public string SenderId { get; set; } = string.Empty;
        public string SenderFirstName { get; set; } = string.Empty;
        public string SenderLastName { get; set; } = string.Empty;
        public string SenderUsername { get; set; } = string.Empty;
        public string SenderProfilePicturePath { get; set; } = string.Empty;

        public string ReceiverId { get; set; } = string.Empty;
        public string ReceiverFirstName { get; set; } = string.Empty;
        public string ReceiverLastName { get; set; } = string.Empty;
        public string ReceiverUsername { get; set; } = string.Empty;
        public string ReceiverProfilePicturePath { get; set; } = string.Empty;

        public FriendRequestState State { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? RespondedAt { get; set; }
        public int MutualFriendsCount { get; set; }
    }
}
