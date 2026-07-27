using System.Security.Claims;
using LinkUpPro.Core.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LinkUpPro.Web.Controllers
{
    [Authorize]
    public class CommentsController : Controller
    {
        private readonly ICommentService _commentService;

        public CommentsController(ICommentService commentService)
        {
            _commentService = commentService;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int postId, string content, int? parentCommentId = null)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId == null) return Challenge();

            var result = await _commentService.AddCommentAsync(userId, postId, content, parentCommentId);
            if (!result.IsSuccess)
            {
                TempData["ErrorMessage"] = result.Error;
            }

            return Redirect(Request.Headers["Referer"].ToString() ?? $"/Posts/Details/{postId}");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int commentId, string content)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId == null) return Challenge();

            var result = await _commentService.UpdateCommentAsync(commentId, userId, content);
            if (!result.IsSuccess)
            {
                TempData["ErrorMessage"] = result.Error;
            }

            return Redirect(Request.Headers["Referer"].ToString() ?? "/Home/Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int commentId)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId == null) return Challenge();

            var result = await _commentService.DeleteCommentAsync(commentId, userId);
            if (!result.IsSuccess)
            {
                TempData["ErrorMessage"] = result.Error;
            }

            return Redirect(Request.Headers["Referer"].ToString() ?? "/Home/Index");
        }
    }
}
