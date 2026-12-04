using Chess.Models;
using Chess.Service.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Security.Claims;

namespace Chess.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IUserService _userService;
        public HomeController(ILogger<HomeController> logger, IUserService userService)
        {
            _logger = logger;
            _userService = userService;
        }

        public IActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!long.TryParse(userIdStr, out long userId))
                return RedirectToAction("Login", "Login");

            var response = await _userService.GetByIdAsync(userId);
            if (response.Data == null)
                return RedirectToAction("Login", "Login");

            var user = response.Data;

            // Загружаем историю матчей
            var matchesResponse = await _userService.GetMatchesByUserIdAsync(userId);

            var model = new ProfileViewModel
            {
                Login = user.Login,
                DisplayName = user.DisplayName,
                Email = user.Email,
                EloRating = user.EloRating,
                CreatedAt = user.CreatedAt,
                Matches = matchesResponse.Data?.ToList() ?? new List<Domain.Entities.Match>()
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditProfile(string login, string displayName)
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!long.TryParse(userIdStr, out long userId))
                return RedirectToAction("Login", "Login");

            var response = await _userService.GetByIdAsync(userId);
            if (response.Data != null)
            {
                var user = response.Data;

                if (!string.IsNullOrWhiteSpace(login))
                    user.Login = login;
                if (!string.IsNullOrWhiteSpace(displayName))
                    user.DisplayName = displayName;

                await _userService.UpdateAsync(user);
            }

            return RedirectToAction("Profile");
        }
        public IActionResult Privacy()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Leaderboard()
        {
            var response = await _userService.GetTopPlayersAsync(100);
            var users = response.Data ?? new List<Domain.Entities.User>();

            var currentUserIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            long.TryParse(currentUserIdStr, out long currentUserId);

            var model = users.Select((u, index) => new LeaderboardViewModel
            {
                Rank = index + 1,
                DisplayName = u.DisplayName,
                EloRating = u.EloRating,
                IsCurrentUser = u.Id == currentUserId
            }).ToList();

            return View(model);
        }
    }
}
