namespace LinkUpPro.Core.Application.ViewModels.Profile
{
    public class ProfileViewModel
    {
        public string Id { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string ProfilePicturePath { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}
