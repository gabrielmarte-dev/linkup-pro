using LinkUpPro.Core.Application.Interfaces;
using LinkUpPro.Core.Application.ViewModels.Auth;
using Microsoft.AspNetCore.Mvc;

namespace LinkUpPro.Web.Controllers
{
    public class AccountController : Controller
    {
        private readonly IAuthService _authService;

        public AccountController(IAuthService authService)
        {
            _authService = authService;
        }

        private IActionResult? RedirectIfAuthenticated()
        {
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Home");
            }
            return null;
        }

        #region Registro
        [HttpGet]
        public IActionResult Register()
        {
            var redirect = RedirectIfAuthenticated();
            if (redirect != null) return redirect;

            return View(new RegisterViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            var redirect = RedirectIfAuthenticated();
            if (redirect != null) return redirect;

            if (model.ProfilePicture != null)
            {
                var extension = Path.GetExtension(model.ProfilePicture.FileName).ToLower();
                if (extension != ".jpg" && extension != ".jpeg" && extension != ".png" && extension != ".webp")
                {
                    ModelState.AddModelError("ProfilePicture", "La foto de perfil debe ser una imagen válida (.jpg, .jpeg, .png, .webp).");
                }

                if (model.ProfilePicture.Length > 5 * 1024 * 1024)
                {
                    ModelState.AddModelError("ProfilePicture", "La foto de perfil no debe superar los 5 MB.");
                }
            }
            else
            {
                ModelState.AddModelError("ProfilePicture", "La foto de perfil es obligatoria.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            string origin = $"{Request.Scheme}://{Request.Host}";
            var result = await _authService.RegisterAsync(model, origin);

            if (result.IsFailure)
            {
                ModelState.AddModelError(string.Empty, result.Error);
                return View(model);
            }

            TempData["SuccessMessage"] = "Su cuenta fue creada correctamente. Hemos enviado un enlace de activación a su correo electrónico.";
            return RedirectToAction("Login");
        }
        #endregion

        #region Inicio de Sesión
        [HttpGet]
        public IActionResult Login()
        {
            var redirect = RedirectIfAuthenticated();
            if (redirect != null) return redirect;

            return View(new LoginViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            var redirect = RedirectIfAuthenticated();
            if (redirect != null) return redirect;

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = await _authService.LoginAsync(model);

            if (result.IsFailure)
            {
                ModelState.AddModelError(string.Empty, result.Error);
                return View(model);
            }

            var loginResult = result.Value;

            if (loginResult.IsNotActive)
            {
                ModelState.AddModelError(string.Empty, "Su cuenta se encuentra inactiva. Debe activarla mediante el enlace enviado a su correo electrónico.");
                return View(model);
            }

            if (loginResult.IsLockedOut)
            {
                ModelState.AddModelError(string.Empty, "La cuenta se encuentra bloqueada temporalmente debido a varios intentos fallidos. Inténtelo nuevamente en 15 minutos o restablezca su contraseña.");
                return View(model);
            }

            return RedirectToAction("Index", "Home");
        }
        #endregion

        #region Confirmación de Correo
        [HttpGet]
        public async Task<IActionResult> ConfirmEmail(string userId, string token)
        {
            if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(token))
            {
                TempData["ErrorMessage"] = "El enlace de activación no es válido.";
                return RedirectToAction("Login");
            }

            var result = await _authService.ConfirmEmailAsync(userId, token);
            if (result.IsSuccess)
            {
                TempData["SuccessMessage"] = result.Value;
            }
            else
            {
                TempData["ErrorMessage"] = result.Error;
            }

            return RedirectToAction("Login");
        }
        #endregion

        #region Reenvío de Activación
        [HttpGet]
        public IActionResult ResendActivation()
        {
            var redirect = RedirectIfAuthenticated();
            if (redirect != null) return redirect;

            return View(new ResendActivationViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResendActivation(ResendActivationViewModel model)
        {
            var redirect = RedirectIfAuthenticated();
            if (redirect != null) return redirect;

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            string origin = $"{Request.Scheme}://{Request.Host}";
            var result = await _authService.ResendActivationEmailAsync(model, origin);

            if (result.IsFailure)
            {
                ModelState.AddModelError(string.Empty, result.Error);
                return View(model);
            }

            TempData["SuccessMessage"] = "Si la cuenta existe y todavía no ha sido activada, recibirá un nuevo enlace de activación.";
            return RedirectToAction("Login");
        }
        #endregion

        #region Recuperación de Contraseña (Olvidó Contraseña)
        [HttpGet]
        public IActionResult ForgotPassword()
        {
            var redirect = RedirectIfAuthenticated();
            if (redirect != null) return redirect;

            return View(new ForgotPasswordViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
        {
            var redirect = RedirectIfAuthenticated();
            if (redirect != null) return redirect;

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            string origin = $"{Request.Scheme}://{Request.Host}";
            var result = await _authService.ForgotPasswordAsync(model, origin);

            if (result.IsFailure)
            {
                ModelState.AddModelError(string.Empty, result.Error);
                return View(model);
            }

            TempData["SuccessMessage"] = "Si el nombre de usuario corresponde a una cuenta registrada, recibirá un enlace para restablecer su contraseña.";
            return RedirectToAction("Login");
        }
        #endregion

        #region Restablecer Contraseña
        [HttpGet]
        public IActionResult ResetPassword(string userId, string token)
        {
            var redirect = RedirectIfAuthenticated();
            if (redirect != null) return redirect;

            if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(token))
            {
                TempData["ErrorMessage"] = "El enlace para restablecer la contraseña no es válido.";
                return RedirectToAction("Login");
            }

            return View(new ResetPasswordViewModel { UserId = userId, Token = token });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            var redirect = RedirectIfAuthenticated();
            if (redirect != null) return redirect;

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = await _authService.ResetPasswordAsync(model);

            if (result.IsFailure)
            {
                ModelState.AddModelError(string.Empty, result.Error);
                return View(model);
            }

            TempData["SuccessMessage"] = "Su contraseña fue restablecida correctamente. Ya puede iniciar sesión.";
            return RedirectToAction("Login");
        }
        #endregion

        #region Cerrar Sesión
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _authService.LogoutAsync();
            return RedirectToAction("Login");
        }
        #endregion
    }
}
