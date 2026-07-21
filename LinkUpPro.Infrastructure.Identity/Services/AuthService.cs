using System.Text;
using LinkUpPro.Core.Application.Common;
using LinkUpPro.Core.Application.DTOs;
using LinkUpPro.Core.Application.Interfaces;
using LinkUpPro.Core.Application.ViewModels.Auth;
using LinkUpPro.Core.Domain.Entities;
using LinkUpPro.Core.Domain.Interfaces;
using LinkUpPro.Infrastructure.Identity.Entities;
using Microsoft.AspNetCore.Identity;

namespace LinkUpPro.Infrastructure.Identity.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IUserRepository _userRepository;
        private readonly IEmailService _emailService;
        private readonly IFileStorageService _fileStorageService;

        public AuthService(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            IUserRepository userRepository,
            IEmailService emailService,
            IFileStorageService fileStorageService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _userRepository = userRepository;
            _emailService = emailService;
            _fileStorageService = fileStorageService;
        }

        public async Task<Result> RegisterAsync(RegisterViewModel model, string origin)
        {
            var existingUserByUsername = await _userManager.FindByNameAsync(model.Username);
            if (existingUserByUsername != null)
            {
                return Result.Failure("Este nombre de usuario ya se encuentra registrado.");
            }

            var existingUserByEmail = await _userManager.FindByEmailAsync(model.Email);
            if (existingUserByEmail != null)
            {
                return Result.Failure("Este correo electrónico ya se encuentra registrado.");
            }

            string profilePicturePath = string.Empty;
            if (model.ProfilePicture != null)
            {
                using (var stream = model.ProfilePicture.OpenReadStream())
                {
                    profilePicturePath = await _fileStorageService.SaveFileAsync(stream, model.ProfilePicture.FileName, "profiles");
                }
            }

            var appUser = new ApplicationUser
            {
                UserName = model.Username.Trim(),
                Email = model.Email.Trim(),
                PhoneNumber = model.PhoneNumber.Trim()
            };

            var createResult = await _userManager.CreateAsync(appUser, model.Password);
            if (!createResult.Succeeded)
            {
                _fileStorageService.DeleteFile(profilePicturePath);

                var sb = new StringBuilder();
                foreach (var error in createResult.Errors)
                {
                    sb.AppendLine(error.Description);
                }
                return Result.Failure(sb.ToString());
            }

            var domainUser = new User
            {
                Id = appUser.Id,
                UserName = model.Username.Trim(),
                Email = model.Email.Trim(),
                FirstName = model.FirstName.Trim(),
                LastName = model.LastName.Trim(),
                PhoneNumber = model.PhoneNumber.Trim(),
                ProfilePicturePath = profilePicturePath,
                IsActive = false,
                LastActivationEmailSent = DateTime.UtcNow,
                CreatedAt = DateTime.UtcNow
            };

            await _userRepository.AddAsync(domainUser);

            var token = await _userManager.GenerateEmailConfirmationTokenAsync(appUser);
            var activationUrl = $"{origin}/Account/ConfirmEmail?userId={appUser.Id}&token={Uri.EscapeDataString(token)}";

            await _emailService.SendActivationEmailAsync(model.Email, $"{model.FirstName} {model.LastName}", activationUrl);

            return Result.Success();
        }

        public async Task<Result<LoginResult>> LoginAsync(LoginViewModel model)
        {
            var appUser = await _userManager.FindByNameAsync(model.Username);
            if (appUser == null)
            {
                return Result<LoginResult>.Failure("El nombre de usuario o la contraseña son incorrectos.");
            }

            var domainUser = await _userRepository.GetByIdAsync(appUser.Id);
            if (domainUser == null || !domainUser.IsActive)
            {
                return Result<LoginResult>.Success(new LoginResult { IsNotActive = true });
            }

            var result = await _signInManager.PasswordSignInAsync(appUser, model.Password, model.RememberMe, lockoutOnFailure: true);
            
            if (result.Succeeded)
            {
                return Result<LoginResult>.Success(new LoginResult { Succeeded = true });
            }

            if (result.IsLockedOut)
            {
                return Result<LoginResult>.Success(new LoginResult { IsLockedOut = true });
            }

            return Result<LoginResult>.Failure("El nombre de usuario o la contraseña son incorrectos.");
        }

        public async Task LogoutAsync()
        {
            await _signInManager.SignOutAsync();
        }

        public async Task<Result<string>> ConfirmEmailAsync(string userId, string token)
        {
            var appUser = await _userManager.FindByIdAsync(userId);
            if (appUser == null)
            {
                return Result<string>.Failure("El enlace de activación no es válido o ya fue utilizado.");
            }

            var result = await _userManager.ConfirmEmailAsync(appUser, token);
            if (result.Succeeded)
            {
                var domainUser = await _userRepository.GetByIdAsync(userId);
                if (domainUser != null)
                {
                    domainUser.IsActive = true;
                    await _userRepository.UpdateAsync(domainUser, domainUser.Id);
                }
                return Result<string>.Success("Su cuenta fue activada correctamente. Ya puede iniciar sesión.");
            }

            return Result<string>.Failure("El enlace de activación ha vencido o no es válido. Solicite uno nuevo.");
        }

        public async Task<Result> ForgotPasswordAsync(ForgotPasswordViewModel model, string origin)
        {
            var appUser = await _userManager.FindByNameAsync(model.Username);
            if (appUser == null)
            {
                return Result.Success();
            }

            var domainUser = await _userRepository.GetByIdAsync(appUser.Id);
            if (domainUser == null)
            {
                return Result.Success();
            }

            var token = await _userManager.GeneratePasswordResetTokenAsync(appUser);
            var resetUrl = $"{origin}/Account/ResetPassword?userId={appUser.Id}&token={Uri.EscapeDataString(token)}";

            await _emailService.SendResetPasswordEmailAsync(appUser.Email!, $"{domainUser.FirstName} {domainUser.LastName}", resetUrl);

            return Result.Success();
        }

        public async Task<Result> ResetPasswordAsync(ResetPasswordViewModel model)
        {
            var appUser = await _userManager.FindByIdAsync(model.UserId);
            if (appUser == null)
            {
                return Result.Failure("El enlace de restablecimiento no es válido.");
            }

            var result = await _userManager.ResetPasswordAsync(appUser, model.Token, model.NewPassword);
            if (result.Succeeded)
            {
                await _userManager.UpdateSecurityStampAsync(appUser);
                await _userManager.SetLockoutEndDateAsync(appUser, null);
                await _userManager.ResetAccessFailedCountAsync(appUser);

                return Result.Success();
            }

            var sb = new StringBuilder();
            foreach (var error in result.Errors)
            {
                sb.AppendLine(error.Description);
            }
            return Result.Failure(sb.ToString().Contains("InvalidToken") 
                ? "El enlace para restablecer la contraseña ha vencido o no es válido. Solicite uno nuevo." 
                : sb.ToString());
        }

        public async Task<Result> ResendActivationEmailAsync(ResendActivationViewModel model, string origin)
        {
            var appUser = await _userManager.FindByNameAsync(model.Username);
            if (appUser == null)
            {
                return Result.Success();
            }

            var domainUser = await _userRepository.GetByIdAsync(appUser.Id);
            if (domainUser == null)
            {
                return Result.Success();
            }

            if (domainUser.IsActive)
            {
                return Result.Success();
            }

            if (domainUser.LastActivationEmailSent.HasValue && 
                DateTime.UtcNow - domainUser.LastActivationEmailSent.Value < TimeSpan.FromMinutes(5))
            {
                return Result.Failure("Debe esperar al menos 5 minutos entre solicitudes de reenvío de activación.");
            }

            var token = await _userManager.GenerateEmailConfirmationTokenAsync(appUser);
            domainUser.LastActivationEmailSent = DateTime.UtcNow;
            await _userRepository.UpdateAsync(domainUser, domainUser.Id);

            var activationUrl = $"{origin}/Account/ConfirmEmail?userId={appUser.Id}&token={Uri.EscapeDataString(token)}";

            await _emailService.SendActivationResendEmailAsync(appUser.Email!, $"{domainUser.FirstName} {domainUser.LastName}", activationUrl);

            return Result.Success();
        }
    }
}
