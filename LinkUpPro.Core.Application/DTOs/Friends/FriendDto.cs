namespace LinkUpPro.Core.Application.DTOs.Friends
{
    public class FriendDto
    {
        public string Id { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string ProfilePicturePath { get; set; } = string.Empty;
        public int MutualFriendsCount { get; set; }
    }
}
