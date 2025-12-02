using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using ArtTrainer.Models;
using ArtTrainer.Services;
using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;

namespace ArtTrainer.Controllers
{
    public class HomeController : Controller
    {
        private readonly IGeminiService _geminiService;
        private readonly ILogger<HomeController> _logger;
        private readonly ISessionService _sessionService;
        private readonly UserManager<User> _userManager;
        private readonly IUserService _userService;
        private readonly IWebHostEnvironment _environment;

        public HomeController(
            IGeminiService geminiService,
            ILogger<HomeController> logger,
            ISessionService sessionService,
            UserManager<User> userManager,
            IUserService userService,
            IWebHostEnvironment environment)
        {
            _geminiService = geminiService;
            _logger = logger;
            _sessionService = sessionService;
            _userManager = userManager;
            _userService = userService;
            _environment = environment;
        }

        [HttpGet]
        public IActionResult Index()
        {
            _logger.LogInformation("GET Index - Displaying main page");

            // Если пользователь авторизован, получаем его предпочтения
            if (User.Identity?.IsAuthenticated == true)
            {
                ViewData["UserAuthenticated"] = true;
            }

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GenerateExercise([FromForm] ArtRequest request)
        {
            _logger.LogInformation("POST GenerateExercise - Theme: {Theme}, Difficulty: {Difficulty}, Style: {Style}",
                request.Theme, request.Difficulty, request.Style);

            try
            {
                if (string.IsNullOrWhiteSpace(request.Theme))
                {
                    _logger.LogWarning("GenerateExercise - Empty theme provided");
                    TempData["Error"] = "Пожалуйста, введите тему для тренировки";
                    return RedirectToAction(nameof(Index));
                }

                var exercise = await _geminiService.GenerateExerciseAsync(request.Theme, request.Difficulty, request.Style);

                _logger.LogInformation("GenerateExercise - Successfully generated exercise");

                var cacheKey = Guid.NewGuid().ToString();

                // Сохраняем в БД вместо памяти
                await _sessionService.SetSessionDataAsync(
                    cacheKey,
                    "exercise",
                    exercise,
                    User.Identity?.IsAuthenticated == true ? _userManager.GetUserId(User) : null
                );

                return RedirectToAction("Exercise", new { id = cacheKey });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GenerateExercise - Error generating exercise for theme: {Theme}", request.Theme);
                TempData["Error"] = "Извините, ИИ сейчас недоступен :( Пожалуйста, попробуйте позже.";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        public async Task<IActionResult> GetTrainingMaterials([FromBody] TrainingMaterialsRequest request)
        {
            try
            {
                _logger.LogInformation("POST GetTrainingMaterials - Theme: {Theme}, Style: {Style}, Difficulty: {Difficulty}",
                    request.Theme, request.Style, request.Difficulty);

                // Получаем материалы от Gemini
                var trainingMaterials = await _geminiService.GetTrainingMaterialsAsync(request.Theme, request.Style, request.Difficulty, request.Assignment);

                return Json(new
                {
                    success = true,
                    colorPalette = trainingMaterials.ColorPalette,
                    aiTips = trainingMaterials.AITips,
                    resources = trainingMaterials.Resources,
                    pinterestQueries = trainingMaterials.PinterestQueries,
                    additionalMaterials = trainingMaterials.AdditionalMaterials,
                    estimatedTime = trainingMaterials.EstimatedTime
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetTrainingMaterials - Error getting training materials");
                return Json(new
                {
                    success = false,
                    error = ex.Message
                });
            }
        }

        [HttpGet]
        public async Task<IActionResult> Exercise(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                _logger.LogWarning("GET Exercise - Invalid cache key: {Id}", id);
                TempData["Error"] = "Тренировка не найдена или устарела. Пожалуйста, сгенерируйте новую тренировку.";
                return RedirectToAction(nameof(Index));
            }

            var exercise = await _sessionService.GetSessionDataAsync<ArtExercise>(id, "exercise");

            if (exercise == null)
            {
                _logger.LogWarning("GET Exercise - Exercise not found for key: {Id}", id);
                TempData["Error"] = "Тренировка не найдена или устарела. Пожалуйста, сгенерируйте новую тренировку.";
                return RedirectToAction(nameof(Index));
            }

            _logger.LogInformation("GET Exercise - Displaying exercise for theme: {Theme}", exercise.Theme);
            return View(exercise);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EvaluateArtwork(
            [FromForm] string theme,
            [FromForm] string assignment,
            [FromForm] string difficulty,
            [FromForm] string style,
            [FromForm] IFormFile artwork)
        {
            _logger.LogInformation("POST EvaluateArtwork - Theme: {Theme}, Difficulty: {Difficulty}, Style: {Style}",
                theme, difficulty, style);

            try
            {
                if (artwork == null || artwork.Length == 0)
                {
                    TempData["Error"] = "Пожалуйста, загрузите изображение";
                    return RedirectToAction(nameof(Index));
                }

                // Проверка размера файла
                if (artwork.Length > 10 * 1024 * 1024) // 10MB
                {
                    TempData["Error"] = "Размер файла не должен превышать 10MB";
                    return RedirectToAction(nameof(Index));
                }

                // Проверка типа файла
                var allowedTypes = new[] { "image/jpeg", "image/png", "image/gif", "image/webp" };
                if (!allowedTypes.Contains(artwork.ContentType))
                {
                    TempData["Error"] = "Поддерживаются только файлы JPG, PNG, GIF и WEBP";
                    return RedirectToAction(nameof(Index));
                }

                using var memoryStream = new MemoryStream();
                await artwork.CopyToAsync(memoryStream);
                var imageData = memoryStream.ToArray();

                _logger.LogInformation("EvaluateArtwork - Processing artwork evaluation with AI...");

                var evaluation = await _geminiService.EvaluateArtworkAsync(theme, assignment, imageData, difficulty, style);

                _logger.LogInformation("EvaluateArtwork - Evaluation completed. Score: {Score}, Professional: {IsProfessionalLevel}",
                    evaluation.Score, evaluation.IsProfessionalLevel);

                var cacheKey = Guid.NewGuid().ToString();

                // Сохраняем оценку в БД
                await _sessionService.SetSessionDataAsync(
                    cacheKey,
                    "evaluation",
                    evaluation,
                    User.Identity?.IsAuthenticated == true ? _userManager.GetUserId(User) : null
                );

                // Сохраняем тему задания для оценки
                await _sessionService.SetSessionDataAsync(
                    cacheKey,
                    "exercise_theme",
                    new { Theme = theme, Assignment = assignment, Difficulty = difficulty, Style = style },
                    User.Identity?.IsAuthenticated == true ? _userManager.GetUserId(User) : null
                );

                // Если пользователь авторизован, сохраняем арт в галерею
                if (User.Identity?.IsAuthenticated == true)
                {
                    var user = await _userManager.GetUserAsync(User);
                    if (user != null)
                    {
                        try
                        {
                            var imageUrl = await SaveArtworkImageAsync(artwork);

                            var art = new Artwork
                            {
                                Title = $"Работа: {theme}",
                                Description = assignment,
                                ImageUrl = imageUrl,
                                Theme = theme,
                                Style = style,
                                Difficulty = difficulty,
                                EvaluationScore = evaluation.Score,
                                EvaluationFeedback = evaluation.Strengths + "\n\n" + evaluation.Improvements,
                                IsPublic = true
                            };

                            await _userService.AddArtworkAsync(user.Id, art);
                            _logger.LogInformation("Artwork saved to user gallery: {ArtworkId}", art.Id);
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, "Error saving artwork to user gallery");
                            // Не прерываем процесс оценки из-за ошибки сохранения в галерею
                        }
                    }
                }

                return RedirectToAction("Evaluation", new { id = cacheKey });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "EvaluateArtwork - Error evaluating artwork");
                TempData["Error"] = "Извините, ИИ сейчас недоступен :( Пожалуйста, попробуйте позже.";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpGet]
        public async Task<IActionResult> Evaluation(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                _logger.LogWarning("GET Evaluation - Invalid cache key: {Id}", id);
                TempData["Error"] = "Оценка не найдена или устарела. Пожалуйста, загрузите работу для оценки.";
                return RedirectToAction(nameof(Index));
            }

            var evaluation = await _sessionService.GetSessionDataAsync<ArtEvaluation>(id, "evaluation");
            var themeData = await _sessionService.GetSessionDataAsync<dynamic>(id, "exercise_theme");

            if (evaluation == null)
            {
                _logger.LogWarning("GET Evaluation - Evaluation not found for key: {Id}", id);
                TempData["Error"] = "Оценка не найдена или устарела. Пожалуйста, загрузите работу для оценки.";
                return RedirectToAction(nameof(Index));
            }

            _logger.LogInformation("GET Evaluation - Displaying evaluation. Score: {Score}, Professional: {IsProfessionalLevel}",
                evaluation.Score, evaluation.IsProfessionalLevel);

            var viewModel = new EvaluationViewModel
            {
                Evaluation = evaluation
            };

            if (themeData != null)
            {
                // Динамически извлекаем данные из anonymous type
                var themeProperty = themeData.GetType().GetProperty("Theme");
                var assignmentProperty = themeData.GetType().GetProperty("Assignment");
                var difficultyProperty = themeData.GetType().GetProperty("Difficulty");
                var styleProperty = themeData.GetType().GetProperty("Style");

                viewModel.Theme = themeProperty?.GetValue(themeData) as string ?? string.Empty;
                viewModel.Assignment = assignmentProperty?.GetValue(themeData) as string ?? string.Empty;
                viewModel.Difficulty = difficultyProperty?.GetValue(themeData) as string ?? string.Empty;
                viewModel.Style = styleProperty?.GetValue(themeData) as string ?? string.Empty;

                // Сохраняем контекст в самой оценке для использования в представлении
                evaluation.Difficulty = viewModel.Difficulty;
                evaluation.Style = viewModel.Style;
            }

            return View(viewModel);
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveArtwork(
            [FromForm] string title,
            [FromForm] string description,
            [FromForm] string imageUrl,
            [FromForm] string theme,
            [FromForm] string style,
            [FromForm] string difficulty,
            [FromForm] int? evaluationScore,
            [FromForm] string? evaluationFeedback)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Unauthorized();
            }

            var artwork = new Artwork
            {
                Title = title,
                Description = description,
                ImageUrl = imageUrl,
                Theme = theme,
                Style = style,
                Difficulty = difficulty,
                EvaluationScore = evaluationScore,
                EvaluationFeedback = evaluationFeedback,
                IsPublic = true
            };

            try
            {
                var savedArtwork = await _userService.AddArtworkAsync(user.Id, artwork);
                return Json(new { success = true, artworkId = savedArtwork.Id });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving artwork for user {UserId}", user.Id);
                return Json(new { success = false, error = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> ClearCache(string id)
        {
            if (!string.IsNullOrEmpty(id))
            {
                await _sessionService.ClearSessionDataAsync(id, "exercise");
                await _sessionService.ClearSessionDataAsync(id, "evaluation");
                await _sessionService.ClearSessionDataAsync(id, "exercise_theme");
                await _sessionService.ClearSessionDataAsync(id, "training_materials");

                _logger.LogInformation("Manually cleared cache for key: {Id}", id);
            }
            return Ok();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [HttpGet]
        [Route("/status")]
        public IActionResult Status()
        {
            return Json(new
            {
                status = "OK",
                timestamp = DateTime.UtcNow,
                version = "1.0.0"
            });
        }

        private async Task<string> SaveArtworkImageAsync(IFormFile artworkFile)
        {
            var uploadsPath = Path.Combine(_environment.WebRootPath, "uploads", "artworks");
            Directory.CreateDirectory(uploadsPath);

            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(artworkFile.FileName)}";
            var filePath = Path.Combine(uploadsPath, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await artworkFile.CopyToAsync(stream);
            }

            return $"/uploads/artworks/{fileName}";
        }
    }

    public class TrainingMaterialsRequest
    {
        public string Theme { get; set; } = string.Empty;
        public string Style { get; set; } = string.Empty;
        public string Difficulty { get; set; } = string.Empty;
        public string Assignment { get; set; } = string.Empty;
    }

    public class ErrorViewModel
    {
        public string? RequestId { get; set; }
        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }
}