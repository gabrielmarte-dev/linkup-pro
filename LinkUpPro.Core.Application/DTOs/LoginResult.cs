namespace LinkUpPro.Core.Application.DTOs
{
    public class LoginResult
    {
        public bool Succeeded { get; set; }
        public bool IsLockedOut { get; set; }
        public bool IsNotActive { get; set; }
    }
}
