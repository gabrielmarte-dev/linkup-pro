using System.Security.Claims;
using LinkUpPro.Core.Application.Interfaces;
using LinkUpPro.Core.Application.ViewModels.Friends;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LinkUpPro.Web.Controllers
{
    [Authorize]
    public class FriendRequestsController : Controller
    {
        private readonly IFriendRequestService _friendRequestService;

        public FriendRequestsController(IFriendRequestService friendRequestService)
        {
            _friendRequestService = friendRequestService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login", "Account");
            }

            var receivedResult = await _friendRequestService.GetPendingReceivedRequestsAsync(userId);
            var sentResult = await _friendRequestService.GetSentRequestsHistoryAsync(userId);

            if (receivedResult.IsFailure || sentResult.IsFailure)
            {
                TempData["ErrorMessage"] = "No se pudieron cargar las solicitudes de amistad.";
                return RedirectToAction("Index", "Home");
            }

            var viewModel = new FriendRequestsViewModel
            {
                ReceivedRequests = receivedResult.Value,
                SentRequests = sentResult.Value
            };

            return View(viewModel);
        }

        [HttpGet]
        public async Task<IActionResult> Create(string? searchUsername)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login", "Account");
            }

            var eligibleResult = await _friendRequestService.GetEligibleUsersForRequestAsync(userId, searchUsername);
            if (eligibleResult.IsFailure)
            {
                TempData["ErrorMessage"] = eligibleResult.Error;
                return RedirectToAction("Index");
            }

            var viewModel = new SendRequestViewModel
            {
                SearchUsername = searchUsername,
                EligibleUsers = eligibleResult.Value
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Send(string selectedUserId, string? searchUsername)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login", "Account");
            }

            if (string.IsNullOrEmpty(selectedUserId))
            {
                TempData["ErrorMessage"] = "Debe seleccionar un usuario para enviar la solicitud de amistad.";
                return RedirectToAction("Create", new { searchUsername });
            }

            var result = await _friendRequestService.SendRequestAsync(userId, selectedUserId);
            if (result.IsFailure)
            {
                TempData["ErrorMessage"] = result.Error;
                return RedirectToAction("Create", new { searchUsername });
            }

            TempData["SuccessMessage"] = "La solicitud de amistad fue enviada correctamente.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Accept(int requestId)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login", "Account");
            }

            var result = await _friendRequestService.AcceptRequestAsync(requestId, userId);
            if (result.IsFailure)
            {
                TempData["ErrorMessage"] = result.Error;
            }
            else
            {
                TempData["SuccessMessage"] = "La solicitud fue aceptada correctamente.";
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reject(int requestId)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login", "Account");
            }

            var result = await _friendRequestService.RejectRequestAsync(requestId, userId);
            if (result.IsFailure)
            {
                TempData["ErrorMessage"] = result.Error;
            }
            else
            {
                TempData["SuccessMessage"] = "La solicitud fue rechazada correctamente.";
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int requestId)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login", "Account");
            }

            var result = await _friendRequestService.CancelRequestAsync(requestId, userId);
            if (result.IsFailure)
            {
                TempData["ErrorMessage"] = result.Error;
            }
            else
            {
                TempData["SuccessMessage"] = "La solicitud fue cancelada correctamente.";
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteHistory(int requestId)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login", "Account");
            }

            var result = await _friendRequestService.DeleteFromHistoryAsync(requestId, userId);
            if (result.IsFailure)
            {
                TempData["ErrorMessage"] = result.Error;
            }
            else
            {
                TempData["SuccessMessage"] = "La solicitud fue eliminada de su historial.";
            }

            return RedirectToAction("Index");
        }
    }
}
