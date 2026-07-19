using LinkUpPro.Core.Application.Common;
using LinkUpPro.Core.Application.DTOs;
using LinkUpPro.Core.Application.ViewModels.Auth;

namespace LinkUpPro.Core.Application.Interfaces
{
    public interface IAuthService
    {
        Task<Result> RegisterAsync(RegisterViewModel model, string origin);
        Task<Result<LoginResult>> LoginAsync(LoginViewModel model);
        Task LogoutAsync();
        Task<Result<string>> ConfirmEmailAsync(string userId, string token);
        Task<Result> ForgotPasswordAsync(ForgotPasswordViewModel model, string origin);
        Task<Result> ResetPasswordAsync(ResetPasswordViewModel model);
        Task<Result> ResendActivationEmailAsync(ResendActivationViewModel model, string origin);
    }
}
