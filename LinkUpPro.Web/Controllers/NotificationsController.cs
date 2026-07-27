using System.Security.Claims;
using LinkUpPro.Core.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LinkUpPro.Web.Controllers
{
    [Authorize]
    public class NotificationsController : Controller
    {
        private readonly INotificationService _notificationService;
        private readonly IPostService _postService;

        public NotificationsController(INotificationService notificationService, IPostService postService)
        {
            _notificationService = notificationService;
            _postService = postService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId == null) return Challenge();

            var result = await _notificationService.GetUserNotificationsAsync(userId);
            if (!result.IsSuccess)
            {
                TempData["ErrorMessage"] = result.Error;
                return RedirectToAction("Index", "Home");
            }

            return View(result.Value);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkAllAsRead()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId == null) return Challenge();

            var result = await _notificationService.MarkAllAsReadAsync(userId);
            if (!result.IsSuccess)
            {
                TempData["ErrorMessage"] = result.Error;
            }

            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> ReadAndRedirect(int id, int relatedPostId)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId == null) return Challenge();

            // Marcar la notificacion como leida
            await _notificationService.MarkAsReadAsync(id, userId);

            // Validar acceso y existencia de la publicacion relacionada
            var postResult = await _postService.GetPostDetailsAsync(relatedPostId, userId);
            if (!postResult.IsSuccess)
            {
                var error = postResult.Error;
                if (error.Contains("no se encuentra disponible", System.StringComparison.OrdinalIgnoreCase))
                {
                    TempData["ErrorMessage"] = "Esta publicación ya no se encuentra disponible.";
                }
                else if (error.Contains("permisos", System.StringComparison.OrdinalIgnoreCase))
                {
                    TempData["ErrorMessage"] = "El contenido relacionado con esta notificación ya no se encuentra disponible para usted.";
                }
                else
                {
                    TempData["ErrorMessage"] = error;
                }
                return RedirectToAction("Index");
            }

            return RedirectToAction("Details", "Posts", new { id = relatedPostId });
        }
    }
}
