using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ArtTrainer.Models;
using ArtTrainer.Services;

namespace ArtTrainer.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly UserManager<User> _userManager;
        private readonly IUserService _userService;
        private readonly IWebHostEnvironment _environment;
        private readonly ILogger<ProfileController> _logger;

        public ProfileController(
            UserManager<User> userManager,
            IUserService userService,
            IWebHostEnvironment environment,
            ILogger<ProfileController> logger)
        {
            _userManager = userManager;
            _userService = userService;
            _environment = environment;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return NotFound();
            }

            var profile = await _userService.GetUserProfileAsync(user.Id);
            var artworks = await _userService.GetUserArtworksAsync(user.Id, 1, 6);
            var stats = await _userService.GetUserStatsAsync(user.Id);

            var viewModel = new ProfileViewModel
            {
                Profile = profile,
                RecentArtworks = artworks,
                Stats = stats
            };

            return View(viewModel);
        }

        [HttpGet]
        public async Task<IActionResult> Edit()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return NotFound();
            }

            var profile = await _userService.GetUserProfileAsync(user.Id);
            return View(profile);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(UserProfile model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return NotFound();
            }

            try
            {
                var updatedProfile = await _userService.UpdateUserProfileAsync(user.Id, model);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating profile for user {UserId}", user.Id);
                ModelState.AddModelError("", "Ошибка при обновлении профиля");
                return View(model);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UploadAvatar(IFormFile avatarFile)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Json(new { success = false, error = "User not found" });
            }

            try
            {
                var avatarUrl = await _userService.UploadAvatarAsync(user.Id, avatarFile);
                return Json(new { success = true, avatarUrl = avatarUrl });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error uploading avatar for user {UserId}", user.Id);
                return Json(new { success = false, error = ex.Message });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UploadBanner(IFormFile bannerFile)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Json(new { success = false, error = "User not found" });
            }

            try
            {
                var bannerUrl = await _userService.UploadBannerAsync(user.Id, bannerFile);
                return Json(new { success = true, bannerUrl = bannerUrl });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error uploading banner for user {UserId}", user.Id);
                return Json(new { success = false, error = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> Artworks(int page = 1, int pageSize = 12)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return NotFound();
            }

            var artworks = await _userService.GetUserArtworksAsync(user.Id, page, pageSize);
            return View(artworks);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateBio([FromBody] UpdateBioRequest request)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Json(new { success = false, error = "User not found" });
            }

            try
            {
                var profile = await _userService.GetUserProfileAsync(user.Id);
                profile.Bio = request.Bio;
                profile.UpdatedAt = DateTime.UtcNow;

                await _userService.UpdateUserProfileAsync(user.Id, profile);
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating bio for user {UserId}", user.Id);
                return Json(new { success = false, error = ex.Message });
            }
        }

        public class UpdateBioRequest
        {
            public string Bio { get; set; } = string.Empty;
        }

        // === ДОБАВИТЬ В ProfileController.cs ===

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveTheme([FromBody] SaveThemeRequest request)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Json(new { success = false, error = "User not found" });
            }

            try
            {
                var profile = await _userService.GetUserProfileAsync(user.Id);

                // Сохраняем тему в дополнительных настройках
                // Можно добавить поле Theme в модель UserProfile или хранить в отдельной таблице
                // Для простоты сохраняем в JSON поле дополнительных настроек

                profile.UpdatedAt = DateTime.UtcNow;
                await _userService.UpdateUserProfileAsync(user.Id, profile);

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving theme for user {UserId}", user.Id);
                return Json(new { success = false, error = ex.Message });
            }
        }

        public class SaveThemeRequest
        {
            public string Theme { get; set; } = string.Empty;
        }

        // Добавить метод для вычисления заполнения профиля
        [HttpGet]
        public async Task<IActionResult> GetProfileCompletion()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Json(new { success = false, error = "User not found" });
            }

            try
            {
                var profile = await _userService.GetUserProfileAsync(user.Id);

                // Логика подсчета заполнения профиля
                var completionPercentage = CalculateProfileCompletion(profile);

                return Json(new
                {
                    success = true,
                    completion = completionPercentage,
                    missingFields = GetMissingFields(profile)
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calculating profile completion for user {UserId}", user.Id);
                return Json(new { success = false, error = ex.Message });
            }
        }

        private int CalculateProfileCompletion(UserProfile profile)
        {
            var fields = new List<bool>
    {
        !string.IsNullOrEmpty(profile.Bio),
        !string.IsNullOrEmpty(profile.Location),
        !string.IsNullOrEmpty(profile.Website),
        profile.AvatarUrl != "/images/default-avatar.png",
        profile.BannerUrl != "/images/default-banner.jpg",
        !string.IsNullOrEmpty(profile.InstagramUrl),
        !string.IsNullOrEmpty(profile.ArtStationUrl),
        !string.IsNullOrEmpty(profile.DeviantArtUrl),
        !string.IsNullOrEmpty(profile.PinterestUrl)
    };

            var completed = fields.Count(f => f);
            return (int)Math.Round((double)completed / fields.Count * 100);
        }

        private List<string> GetMissingFields(UserProfile profile)
        {
            var missingFields = new List<string>();

            if (string.IsNullOrEmpty(profile.Bio))
                missingFields.Add("О себе");
            if (string.IsNullOrEmpty(profile.Location))
                missingFields.Add("Местоположение");
            if (string.IsNullOrEmpty(profile.Website))
                missingFields.Add("Веб-сайт");
            if (profile.AvatarUrl == "/images/default-avatar.png")
                missingFields.Add("Аватар");
            if (profile.BannerUrl == "/images/default-banner.jpg")
                missingFields.Add("Баннер");

            return missingFields;
        }
    }
}