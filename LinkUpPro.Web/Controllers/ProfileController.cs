using System.Security.Claims;
using LinkUpPro.Core.Application.Interfaces;
using LinkUpPro.Core.Application.ViewModels.Profile;
using LinkUpPro.Core.Domain.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LinkUpPro.Web.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly IProfileService _profileService;
        private readonly IAuthService _authService;
        private readonly IFriendshipRepository _friendshipRepository;

        public ProfileController(
            IProfileService profileService, 
            IAuthService authService,
            IFriendshipRepository friendshipRepository)
        {
            _profileService = profileService;
            _authService = authService;
            _friendshipRepository = friendshipRepository;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? userId)
        {
            var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(currentUserId))
            {
                return RedirectToAction("Login", "Account");
            }

            var targetUserId = string.IsNullOrEmpty(userId) ? currentUserId : userId;
            bool isOwnProfile = (targetUserId == currentUserId);

            if (!isOwnProfile)
            {
                // Validar que exista una relacion de amistad activa
                var areFriends = await _friendshipRepository.AreFriendsAsync(currentUserId, targetUserId);
                if (!areFriends)
                {
                    TempData["ErrorMessage"] = "No posee permisos para visualizar este perfil.";
                    return RedirectToAction("Index", "Home");
                }
            }

            var result = await _profileService.GetProfileAsync(targetUserId);
            if (result.IsFailure)
            {
                TempData["ErrorMessage"] = result.Error;
                return RedirectToAction("Index", "Home");
            }

            ViewBag.IsOwnProfile = isOwnProfile;
            return View(result.Value);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(string id)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId) || userId != id)
            {
                TempData["ErrorMessage"] = "No posee permisos para modificar este perfil.";
                return RedirectToAction("Index", "Home");
            }

            var result = await _profileService.GetProfileAsync(userId);
            if (result.IsFailure)
            {
                TempData["ErrorMessage"] = result.Error;
                return RedirectToAction("Index", "Home");
            }

            var profile = result.Value;
            var editModel = new EditProfileViewModel
            {
                FirstName = profile.FirstName,
                LastName = profile.LastName,
                PhoneNumber = profile.PhoneNumber,
                ProfilePicturePath = profile.ProfilePicturePath
            };

            return View(editModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, EditProfileViewModel model)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId) || userId != id)
            {
                TempData["ErrorMessage"] = "No posee permisos para modificar este perfil.";
                return RedirectToAction("Index", "Home");
            }

            // Validaciones de formato de imagen (si se sube)
            if (model.ProfilePicture != null)
            {
                var extension = System.IO.Path.GetExtension(model.ProfilePicture.FileName).ToLower();
                if (extension != ".jpg" && extension != ".jpeg" && extension != ".png" && extension != ".webp")
                {
                    ModelState.AddModelError("ProfilePicture", "El archivo seleccionado no tiene un formato de imagen válido.");
                }

                if (model.ProfilePicture.Length > 5 * 1024 * 1024)
                {
                    ModelState.AddModelError("ProfilePicture", "La imagen seleccionada no puede superar los 5 MB.");
                }
            }

            // Validaciones de contraseñas cruzadas en controlador
            bool isChangingPassword = !string.IsNullOrEmpty(model.CurrentPassword) || 
                                     !string.IsNullOrEmpty(model.NewPassword) || 
                                     !string.IsNullOrEmpty(model.ConfirmPassword);

            if (isChangingPassword)
            {
                if (string.IsNullOrEmpty(model.CurrentPassword) || 
                    string.IsNullOrEmpty(model.NewPassword) || 
                    string.IsNullOrEmpty(model.ConfirmPassword))
                {
                    ModelState.AddModelError(string.Empty, "Para cambiar su contraseña debe completar la contraseña actual, la nueva contraseña y su confirmación.");
                }
                else if (model.NewPassword == model.CurrentPassword)
                {
                    ModelState.AddModelError("NewPassword", "La nueva contraseña debe ser diferente de la contraseña actual.");
                }
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = await _profileService.UpdateProfileAsync(model, userId);
            if (result.IsFailure)
            {
                ModelState.AddModelError(string.Empty, result.Error);
                return View(model);
            }

            if (isChangingPassword)
            {
                // Cierre de sesion en cascada
                await _authService.LogoutAsync();
                TempData["SuccessMessage"] = "Su perfil y contraseña fueron actualizados correctamente. Inicie sesión nuevamente.";
                return RedirectToAction("Login", "Account");
            }

            TempData["SuccessMessage"] = "Su perfil fue actualizado correctamente.";
            return RedirectToAction("Index");
        }
    }
}
