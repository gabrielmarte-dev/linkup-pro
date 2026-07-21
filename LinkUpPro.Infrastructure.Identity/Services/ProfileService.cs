using System.Text;
using LinkUpPro.Core.Application.Common;
using LinkUpPro.Core.Application.Interfaces;
using LinkUpPro.Core.Application.ViewModels.Profile;
using LinkUpPro.Core.Domain.Interfaces;
using LinkUpPro.Infrastructure.Identity.Entities;
using Microsoft.AspNetCore.Identity;

namespace LinkUpPro.Infrastructure.Identity.Services
{
    public class ProfileService : IProfileService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IUserRepository _userRepository;
        private readonly IFileStorageService _fileStorageService;

        public ProfileService(
            UserManager<ApplicationUser> userManager,
            IUserRepository userRepository,
            IFileStorageService fileStorageService)
        {
            _userManager = userManager;
            _userRepository = userRepository;
            _fileStorageService = fileStorageService;
        }

        public async Task<Result<ProfileViewModel>> GetProfileAsync(string userId)
        {
            var appUser = await _userManager.FindByIdAsync(userId);
            if (appUser == null)
            {
                return Result<ProfileViewModel>.Failure("El usuario no existe.");
            }

            var domainUser = await _userRepository.GetByIdAsync(userId);
            if (domainUser == null)
            {
                return Result<ProfileViewModel>.Failure("El perfil de usuario no existe.");
            }

            var profile = new ProfileViewModel
            {
                Id = domainUser.Id,
                FirstName = domainUser.FirstName,
                LastName = domainUser.LastName,
                PhoneNumber = domainUser.PhoneNumber,
                Email = appUser.Email ?? string.Empty,
                Username = appUser.UserName ?? string.Empty,
                ProfilePicturePath = domainUser.ProfilePicturePath,
                CreatedAt = domainUser.CreatedAt
            };

            return Result<ProfileViewModel>.Success(profile);
        }

        public async Task<Result> UpdateProfileAsync(EditProfileViewModel model, string userId)
        {
            var appUser = await _userManager.FindByIdAsync(userId);
            if (appUser == null)
            {
                return Result.Failure("El usuario no existe.");
            }

            var domainUser = await _userRepository.GetByIdAsync(userId);
            if (domainUser == null)
            {
                return Result.Failure("El perfil de usuario no existe.");
            }

            // Validar contraseñas condicionalmente si se intenta cambiar clave
            bool isChangingPassword = !string.IsNullOrEmpty(model.CurrentPassword) || 
                                     !string.IsNullOrEmpty(model.NewPassword) || 
                                     !string.IsNullOrEmpty(model.ConfirmPassword);

            if (isChangingPassword)
            {
                if (string.IsNullOrEmpty(model.CurrentPassword) || 
                    string.IsNullOrEmpty(model.NewPassword) || 
                    string.IsNullOrEmpty(model.ConfirmPassword))
                {
                    return Result.Failure("Para cambiar su contraseña debe completar la contraseña actual, la nueva contraseña y su confirmación.");
                }

                if (model.NewPassword == model.CurrentPassword)
                {
                    return Result.Failure("La nueva contraseña debe ser diferente de la contraseña actual.");
                }

                if (model.NewPassword != model.ConfirmPassword)
                {
                    return Result.Failure("La nueva contraseña y su confirmación no coinciden.");
                }

                var checkPassword = await _userManager.CheckPasswordAsync(appUser, model.CurrentPassword);
                if (!checkPassword)
                {
                    return Result.Failure("La contraseña actual es incorrecta.");
                }
            }

            // Procesar nueva foto si se proporciona
            string newPicturePath = string.Empty;
            string oldPicturePath = domainUser.ProfilePicturePath;
            bool uploadedNewPicture = false;

            if (model.ProfilePicture != null)
            {
                var extension = Path.GetExtension(model.ProfilePicture.FileName).ToLower();
                if (extension != ".jpg" && extension != ".jpeg" && extension != ".png" && extension != ".webp")
                {
                    return Result.Failure("El archivo seleccionado no tiene un formato de imagen válido.");
                }

                if (model.ProfilePicture.Length > 5 * 1024 * 1024)
                {
                    return Result.Failure("La imagen seleccionada no puede superar los 5 MB.");
                }

                try
                {
                    using (var stream = model.ProfilePicture.OpenReadStream())
                    {
                        newPicturePath = await _fileStorageService.SaveFileAsync(stream, model.ProfilePicture.FileName, "profiles");
                        uploadedNewPicture = true;
                    }
                }
                catch
                {
                    return Result.Failure("No fue posible actualizar la foto de perfil. Inténtelo nuevamente.");
                }
            }

            // Guardar valores anteriores para compensacion (rollback manual)
            var oldFirstName = domainUser.FirstName;
            var oldLastName = domainUser.LastName;
            var oldPhoneNumber = domainUser.PhoneNumber;
            var oldPicPath = domainUser.ProfilePicturePath;

            // Actualizar datos de dominio
            domainUser.FirstName = model.FirstName.Trim();
            domainUser.LastName = model.LastName.Trim();
            domainUser.PhoneNumber = model.PhoneNumber.Trim();
            if (uploadedNewPicture)
            {
                domainUser.ProfilePicturePath = newPicturePath;
            }

            try
            {
                await _userRepository.UpdateAsync(domainUser, domainUser.Id);

                // Mantener sincronizado el telefono en Identity
                appUser.PhoneNumber = model.PhoneNumber.Trim();
                await _userManager.UpdateAsync(appUser);
            }
            catch
            {
                if (uploadedNewPicture)
                {
                    _fileStorageService.DeleteFile(newPicturePath);
                }
                return Result.Failure("Ocurrió un error al actualizar los datos en la base de datos.");
            }

            // Cambiar contraseña si aplica
            if (isChangingPassword)
            {
                var changeResult = await _userManager.ChangePasswordAsync(appUser, model.CurrentPassword!, model.NewPassword!);
                if (!changeResult.Succeeded)
                {
                    // Compensacion: Restaurar datos del negocio antiguos
                    domainUser.FirstName = oldFirstName;
                    domainUser.LastName = oldLastName;
                    domainUser.PhoneNumber = oldPhoneNumber;
                    domainUser.ProfilePicturePath = oldPicPath;
                    await _userRepository.UpdateAsync(domainUser, domainUser.Id);

                    appUser.PhoneNumber = oldPhoneNumber;
                    await _userManager.UpdateAsync(appUser);

                    if (uploadedNewPicture)
                    {
                        _fileStorageService.DeleteFile(newPicturePath);
                    }

                    var sb = new StringBuilder();
                    foreach (var error in changeResult.Errors)
                    {
                        sb.AppendLine(error.Description);
                    }
                    return Result.Failure(sb.ToString());
                }

                // Invalida sesiones activas y cookies de mantener sesion iniciada
                await _userManager.UpdateSecurityStampAsync(appUser);
            }

            // Eliminar fisicamente foto anterior si todo tuvo exito
            if (uploadedNewPicture && !string.IsNullOrEmpty(oldPicturePath) && !oldPicturePath.Contains("default.png"))
            {
                _fileStorageService.DeleteFile(oldPicturePath);
            }

            return Result.Success();
        }
    }
}
