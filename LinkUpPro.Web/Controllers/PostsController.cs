using System.Security.Claims;
using LinkUpPro.Core.Application.Interfaces;
using LinkUpPro.Core.Application.ViewModels.Posts;
using LinkUpPro.Core.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LinkUpPro.Web.Controllers
{
    [Authorize]
    public class PostsController : Controller
    {
        private readonly IPostService _postService;
        private readonly IPostReactionService _postReactionService;

        public PostsController(IPostService postService, IPostReactionService postReactionService)
        {
            _postService = postService;
            _postReactionService = postReactionService;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(HomeFeedViewModel model)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId == null) return Challenge();

            // Validaciones manuales adicionales para condicionamiento de tipo de contenido
            if (model.NewPostContentType == PostContentType.Image && model.NewPostImageFile == null)
            {
                ModelState.AddModelError("NewPostImageFile", "Debe seleccionar una imagen para crear la publicación.");
            }
            else if (model.NewPostContentType == PostContentType.Video && string.IsNullOrEmpty(model.NewPostYouTubeUrl))
            {
                ModelState.AddModelError("NewPostYouTubeUrl", "Debe ingresar un enlace válido de YouTube.");
            }

            if (!ModelState.IsValid)
            {
                // Cargar feed de nuevo para mostrar los errores
                var feedResult = await _postService.GetHomeFeedAsync(userId);
                if (feedResult.IsSuccess)
                {
                    model.Posts = feedResult.Value;
                }
                return View("~/Views/Home/Index.cshtml", model);
            }

            var result = await _postService.CreatePostAsync(
                userId,
                model.NewPostContent,
                model.NewPostContentType,
                model.NewPostPrivacy,
                model.NewPostAllowComments,
                model.NewPostImageFile,
                model.NewPostYouTubeUrl
            );

            if (!result.IsSuccess)
            {
                TempData["ErrorMessage"] = result.Error;
                return RedirectToAction("Index", "Home");
            }

            TempData["SuccessMessage"] = "La publicación fue creada correctamente.";
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId == null) return Challenge();

            var result = await _postService.GetPostDetailsAsync(id, userId);
            if (!result.IsSuccess)
            {
                TempData["ErrorMessage"] = result.Error;
                return RedirectToAction("Index", "Home");
            }

            return View(result.Value);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId == null) return Challenge();

            var result = await _postService.GetPostDetailsAsync(id, userId);
            if (!result.IsSuccess)
            {
                TempData["ErrorMessage"] = result.Error;
                return RedirectToAction("Index", "Home");
            }

            var post = result.Value;
            if (post.UserId != userId)
            {
                TempData["ErrorMessage"] = "No posee permisos para editar esta publicación.";
                return RedirectToAction("Index", "Home");
            }

            var model = new EditPostViewModel
            {
                Id = post.Id,
                Content = post.Content,
                ContentType = post.ContentType,
                ImagePath = post.ImagePath,
                YouTubeUrl = post.ContentType == PostContentType.Video 
                    ? $"https://www.youtube.com/watch?v={post.YouTubeVideoId}" 
                    : null,
                Privacy = post.Privacy,
                AllowComments = post.AllowComments
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, EditPostViewModel model)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId == null) return Challenge();

            if (id != model.Id) return NotFound();

            // Validar multimedia condicional
            if (model.ContentType == PostContentType.Image && string.IsNullOrEmpty(model.ImagePath) && model.NewImageFile == null)
            {
                ModelState.AddModelError("NewImageFile", "Debe seleccionar una imagen para la publicación.");
            }
            else if (model.ContentType == PostContentType.Video && string.IsNullOrEmpty(model.YouTubeUrl))
            {
                ModelState.AddModelError("YouTubeUrl", "Debe ingresar un enlace válido de YouTube.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = await _postService.UpdatePostAsync(
                model.Id,
                userId,
                model.Content,
                model.ContentType,
                model.Privacy,
                model.AllowComments,
                model.NewImageFile,
                model.YouTubeUrl
            );

            if (!result.IsSuccess)
            {
                ModelState.AddModelError(string.Empty, result.Error);
                return View(model);
            }

            TempData["SuccessMessage"] = "La publicación fue actualizada correctamente.";
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId == null) return Challenge();

            var result = await _postService.DeletePostAsync(id, userId);
            if (!result.IsSuccess)
            {
                TempData["ErrorMessage"] = result.Error;
                return RedirectToAction("Index", "Home");
            }

            TempData["SuccessMessage"] = "La publicación fue eliminada correctamente.";
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> React(int postId, ReactionType reactionType)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId == null) return Challenge();

            var result = await _postReactionService.ReactAsync(userId, postId, reactionType);
            if (!result.IsSuccess)
            {
                TempData["ErrorMessage"] = result.Error;
            }

            return Redirect(Request.Headers["Referer"].ToString() ?? "/Home/Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveReaction(int postId)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId == null) return Challenge();

            var result = await _postReactionService.RemoveReactionAsync(userId, postId);
            if (!result.IsSuccess)
            {
                TempData["ErrorMessage"] = result.Error;
            }

            return Redirect(Request.Headers["Referer"].ToString() ?? "/Home/Index");
        }
    }
}
