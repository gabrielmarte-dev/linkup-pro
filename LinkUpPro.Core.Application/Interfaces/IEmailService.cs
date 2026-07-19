namespace LinkUpPro.Core.Application.Interfaces
{
    public interface IEmailService
    {
        Task SendActivationEmailAsync(string email, string name, string activationUrl);
        Task SendResetPasswordEmailAsync(string email, string name, string resetUrl);
        Task SendActivationResendEmailAsync(string email, string name, string activationUrl);
    }
}
