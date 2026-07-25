using System.Security.Claims;
using LinkUpPro.Core.Application.DTOs.Posts;
using LinkUpPro.Core.Application.Interfaces;
using LinkUpPro.Core.Application.ViewModels.Friends;
using LinkUpPro.Core.Domain.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LinkUpPro.Web.Controllers
{
    [Authorize]
    public class FriendsController : Controller
    {
        private readonly IFriendService _friendService;
        private readonly IUserRepository _userRepository;
        private readonly IPostService _postService;
        private readonly IFriendshipRepository _friendshipRepository;

        public FriendsController(
            IFriendService friendService,
            IUserRepository userRepository,
            IPostService postService,
            IFriendshipRepository friendshipRepository)
        {
            _friendService = friendService;
            _userRepository = userRepository;
            _postService = postService;
            _friendshipRepository = friendshipRepository;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? searchName)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login", "Account");
            }

            var friendsResult = await _friendService.GetFriendsListAsync(userId, searchName);
            if (friendsResult.IsFailure)
            {
                TempData["ErrorMessage"] = friendsResult.Error;
                return RedirectToAction("Index", "Home");
            }

            var countResult = await _friendService.GetFriendsCountAsync(userId);

            // Obtener publicaciones de amigos
            var postsResult = await _postService.GetFriendsFeedAsync(userId);
            var friendsPosts = postsResult.IsSuccess ? postsResult.Value : new List<PostDto>();

            var viewModel = new SearchFriendsViewModel
            {
                SearchName = searchName,
                Friends = friendsResult.Value,
                TotalFriendsCount = countResult.Value,
                AvailablePostsCount = friendsPosts.Count,
                FriendsPosts = friendsPosts
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Remove(string friendId)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login", "Account");
            }

            if (string.IsNullOrEmpty(friendId))
            {
                TempData["ErrorMessage"] = "El identificador del amigo no es válido.";
                return RedirectToAction("Index");
            }

            var result = await _friendService.RemoveFriendAsync(userId, friendId);
            if (result.IsFailure)
            {
                TempData["ErrorMessage"] = result.Error;
            }
            else
            {
                TempData["SuccessMessage"] = "La amistad fue eliminada correctamente.";
            }

            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Mutual(string id)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(id))
            {
                return RedirectToAction("Index");
            }

            var result = await _friendService.GetMutualFriendsAsync(userId, id);
            if (result.IsFailure)
            {
                TempData["ErrorMessage"] = result.Error;
                return RedirectToAction("Index");
            }

            return View(result.Value);
        }

        [HttpGet("Friends/Profile/{username}")]
        public async Task<IActionResult> Profile(string username)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                return Challenge();
            }

            var friend = await _userRepository.GetByUsernameAsync(username);
            if (friend == null || !friend.IsActive)
            {
                TempData["ErrorMessage"] = "No posee permisos para visualizar el perfil de este usuario.";
                return RedirectToAction("Index", "Home");
            }

            // Validar amistad activa
            var areFriends = await _friendshipRepository.AreFriendsAsync(userId, friend.Id);
            if (!areFriends)
            {
                TempData["ErrorMessage"] = "No posee permisos para visualizar el perfil de este usuario.";
                return RedirectToAction("Index", "Home");
            }

            // Cantidad de amigos en comun
            var mutualResult = await _friendService.GetMutualFriendsAsync(userId, friend.Id);
            var mutualCount = mutualResult.IsSuccess ? mutualResult.Value.Count : 0;

            // Listar publicaciones creadas por el amigo (privacidad Solo amigos, activas y no eliminadas)
            var postsResult = await _postService.GetFriendsFeedAsync(userId, friendId: friend.Id);
            var posts = postsResult.IsSuccess ? postsResult.Value : new List<PostDto>();

            ViewBag.Friend = friend;
            ViewBag.MutualFriendsCount = mutualCount;
            ViewBag.Posts = posts;

            return View();
        }
    }
}
