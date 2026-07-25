using System.Security.Claims;
using LinkUpPro.Core.Application.Interfaces;
using LinkUpPro.Core.Application.ViewModels.Posts;
using LinkUpPro.Core.Domain.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LinkUpPro.Web.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly IPostService _postService;
        private readonly IUserRepository _userRepository;

        public HomeController(IPostService postService, IUserRepository userRepository)
        {
            _postService = postService;
            _userRepository = userRepository;
        }

        public async Task<IActionResult> Index(
            string? searchContent, 
            string? contentType, 
            DateTime? dateFrom, 
            DateTime? dateTo, 
            string? editState)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId == null) return Challenge();

            // Cargar datos de usuario para el panel de perfil
            var currentUser = await _userRepository.GetByIdAsync(userId);
            ViewBag.CurrentUser = currentUser;

            // Validar rango de fechas
            if (dateFrom.HasValue && dateTo.HasValue && dateFrom.Value > dateTo.Value)
            {
                ModelState.AddModelError("DateFrom", "La fecha inicial no puede ser posterior a la fecha final.");
            }

            var model = new HomeFeedViewModel
            {
                SearchContent = searchContent,
                ContentType = contentType ?? "All",
                DateFrom = dateFrom,
                DateTo = dateTo,
                EditState = editState ?? "All"
            };

            if (ModelState.IsValid)
            {
                var feedResult = await _postService.GetHomeFeedAsync(userId, searchContent, contentType, dateFrom, dateTo, editState);
                if (feedResult.IsSuccess)
                {
                    model.Posts = feedResult.Value;
                }
            }

            return View(model);
        }
    }
}