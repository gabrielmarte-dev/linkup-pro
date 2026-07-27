using System.Security.Claims;
using LinkUpPro.Core.Application.DTOs.Battleship;
using LinkUpPro.Core.Application.Interfaces;
using LinkUpPro.Core.Domain.Interfaces;
using LinkUpPro.Core.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LinkUpPro.Web.Controllers
{
    [Authorize]
    public class BattleshipController : Controller
    {
        private readonly IBattleshipService _battleshipService;
        private readonly IFriendService _friendService;
        private readonly IBattleshipRepository _battleshipRepository;

        public BattleshipController(
            IBattleshipService battleshipService,
            IFriendService friendService,
            IBattleshipRepository battleshipRepository)
        {
            _battleshipService = battleshipService;
            _friendService = friendService;
            _battleshipRepository = battleshipRepository;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId)) return Challenge();

            // Verificar inactividad para todas las partidas del usuario antes de listar
            await _battleshipService.CheckAndProcessTimeoutsAsync(userId);

            var activeResult = await _battleshipService.GetActiveMatchesForUserAsync(userId);
            var historyResult = await _battleshipService.GetMatchHistoryForUserAsync(userId);

            var activeMatches = activeResult.IsSuccess ? activeResult.Value : new List<MatchDto>();
            var historyMatches = historyResult.IsSuccess ? historyResult.Value : new List<MatchDto>();

            // Resumen Metrico Superior (solo de partidas finalizadas)
            var totalPlayed = historyMatches.Count;
            var wonCount = historyMatches.Count(m => m.WinnerId == userId);
            var lostCount = totalPlayed - wonCount;

            ViewBag.ActiveMatches = activeMatches;
            ViewBag.HistoryMatches = historyMatches;
            ViewBag.TotalPlayed = totalPlayed;
            ViewBag.WonCount = wonCount;
            ViewBag.LostCount = lostCount;

            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Create(string? searchUsername)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId)) return Challenge();

            var friendsResult = await _friendService.GetFriendsListAsync(userId, searchUsername);
            var friends = friendsResult.IsSuccess ? friendsResult.Value : new();

            // Exclusion de amigos con quienes ya hay una partida activa
            var availableFriends = new List<Core.Application.DTOs.Friends.FriendDto>();
            foreach (var friend in friends)
            {
                var hasActive = await _battleshipRepository.HasActiveMatchBetweenUsersAsync(userId, friend.Id);
                if (!hasActive)
                {
                    availableFriends.Add(friend);
                }
            }

            ViewBag.SearchUsername = searchUsername;
            return View(availableFriends);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> StartMatch(string opponentUserId)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId)) return Challenge();

            var result = await _battleshipService.CreateMatchAsync(userId, opponentUserId);
            if (result.IsFailure)
            {
                TempData["ErrorMessage"] = result.Error;
                return RedirectToAction(nameof(Index));
            }

            return RedirectToAction(nameof(SetupBoard), new { id = result.Value.Id });
        }

        [HttpGet]
        public async Task<IActionResult> SetupBoard(int id)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId)) return Challenge();

            // Validar si la partida ya avanzo de fase
            var matchResult = await _battleshipService.GetMatchDetailsAsync(id, userId);
            if (matchResult.IsFailure)
            {
                TempData["ErrorMessage"] = matchResult.Error;
                return RedirectToAction(nameof(Index));
            }

            var match = matchResult.Value;
            if (match.State == MatchState.Playing)
            {
                return RedirectToAction(nameof(Play), new { id });
            }
            if (match.State == MatchState.Finished)
            {
                return RedirectToAction(nameof(Details), new { id });
            }

            var vmResult = await _battleshipService.GetSetupBoardViewModelAsync(id, userId);
            if (vmResult.IsFailure)
            {
                TempData["ErrorMessage"] = vmResult.Error;
                return RedirectToAction(nameof(Index));
            }

            return View(vmResult.Value);
        }

        [HttpPost]
        public async Task<IActionResult> PositionShip(int matchId, ShipType shipType, int row, int col, ShipDirection direction)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId)) return Json(new { success = false, message = "Sesión no válida." });

            var result = await _battleshipService.PositionShipAsync(matchId, userId, shipType, row, col, direction);
            if (result.IsFailure)
            {
                return Json(new { success = false, message = result.Error });
            }

            return Json(new { success = true });
        }

        [HttpGet]
        public async Task<IActionResult> Play(int id)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId)) return Challenge();

            var matchResult = await _battleshipService.GetMatchDetailsAsync(id, userId);
            if (matchResult.IsFailure)
            {
                TempData["ErrorMessage"] = matchResult.Error;
                return RedirectToAction(nameof(Index));
            }

            var match = matchResult.Value;
            if (match.State == MatchState.Configuring)
            {
                return RedirectToAction(nameof(SetupBoard), new { id });
            }
            if (match.State == MatchState.Finished)
            {
                return RedirectToAction(nameof(Details), new { id });
            }

            var vmResult = await _battleshipService.GetPlayViewModelAsync(id, userId);
            if (vmResult.IsFailure)
            {
                TempData["ErrorMessage"] = vmResult.Error;
                return RedirectToAction(nameof(Index));
            }

            return View(vmResult.Value);
        }

        [HttpPost]
        public async Task<IActionResult> Attack(int matchId, int row, int col)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId)) return Json(new { success = false, message = "Sesión no válida." });

            var result = await _battleshipService.AttackCellAsync(matchId, userId, row, col);
            if (result.IsFailure)
            {
                return Json(new { success = false, message = result.Error });
            }

            // Obtener el estado actualizado del juego para ver si finalizo
            var matchResult = await _battleshipService.GetMatchDetailsAsync(matchId, userId);
            var finished = matchResult.IsSuccess && matchResult.Value.State == MatchState.Finished;

            return Json(new { success = true, isHit = result.Value.IsHit, isFinished = finished });
        }

        [HttpGet]
        public async Task<IActionResult> SurrenderConfirm(int id)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId)) return Challenge();

            var result = await _battleshipService.GetMatchDetailsAsync(id, userId);
            if (result.IsFailure)
            {
                TempData["ErrorMessage"] = result.Error;
                return RedirectToAction(nameof(Index));
            }

            return View(result.Value);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Surrender(int id)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId)) return Challenge();

            var result = await _battleshipService.SurrenderMatchAsync(id, userId);
            if (result.IsFailure)
            {
                TempData["ErrorMessage"] = result.Error;
            }
            else
            {
                TempData["SuccessMessage"] = "Te has rendido de la partida.";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId)) return Challenge();

            var vmResult = await _battleshipService.GetMatchDetailsViewModelAsync(id, userId);
            if (vmResult.IsFailure)
            {
                TempData["ErrorMessage"] = vmResult.Error;
                return RedirectToAction(nameof(Index));
            }

            return View(vmResult.Value);
        }
    }
}
