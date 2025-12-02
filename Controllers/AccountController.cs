using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ArtTrainer.Models;
using System.Security.Claims;
using ArtTrainer.Services; // Добавьте эту строку

namespace ArtTrainer.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;
        private readonly ILogger<AccountController> _logger;

        public AccountController(
            UserManager<User> userManager,
            SignInManager<User> signInManager,
            ILogger<AccountController> logger)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;

            if (ModelState.IsValid)
            {
                var result = await _signInManager.PasswordSignInAsync(
                    model.Email, model.Password, model.RememberMe, lockoutOnFailure: false);

                if (result.Succeeded)
                {
                    _logger.LogInformation("User logged in.");
                    return RedirectToLocal(returnUrl);
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Неверный email или пароль");
                    return View(model);
                }
            }

            return View(model);
        }

        [HttpGet]
        public IActionResult Register(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model, string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            _logger.LogInformation("Register POST started for email: {Email}", model.Email);

            if (ModelState.IsValid)
            {
                _logger.LogInformation("Model state is valid");

                try
                {
                    var user = new User
                    {
                        UserName = model.Email,
                        Email = model.Email,
                        DisplayName = model.DisplayName,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    };

                    _logger.LogInformation("Creating user: {Email}", model.Email);
                    var result = await _userManager.CreateAsync(user, model.Password);

                    if (result.Succeeded)
                    {
                        _logger.LogInformation("User created successfully: {Email}", model.Email);

                        // Создаем профиль пользователя
                        try
                        {
                            var profileService = HttpContext.RequestServices.GetRequiredService<IUserService>();
                            var profile = new UserProfile
                            {
                                UserId = user.Id,
                                CreatedAt = DateTime.UtcNow,
                                UpdatedAt = DateTime.UtcNow
                            };
                            await profileService.UpdateUserProfileAsync(user.Id, profile);
                            _logger.LogInformation("User profile created for: {Email}", model.Email);
                        }
                        catch (Exception profileEx)
                        {
                            _logger.LogWarning(profileEx, "Failed to create user profile for: {Email}", model.Email);
                            // Продолжаем даже если профиль не создался
                        }

                        // Добавляем пользователя в роль User
                        try
                        {
                            await _userManager.AddToRoleAsync(user, "User");
                            _logger.LogInformation("User added to role: {Email}", model.Email);
                        }
                        catch (Exception roleEx)
                        {
                            _logger.LogWarning(roleEx, "Failed to add user to role: {Email}", model.Email);
                            // Продолжаем даже если роль не добавилась
                        }

                        await _signInManager.SignInAsync(user, isPersistent: false);
                        _logger.LogInformation("User signed in: {Email}", model.Email);

                        return RedirectToLocal(returnUrl);
                    }
                    else
                    {
                        _logger.LogWarning("User creation failed for {Email}. Errors: {Errors}",
                            model.Email, string.Join(", ", result.Errors.Select(e => e.Description)));

                        foreach (var error in result.Errors)
                        {
                            ModelState.AddModelError(string.Empty, error.Description);
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error during user registration for: {Email}", model.Email);
                    ModelState.AddModelError(string.Empty, "Ошибка при регистрации. Попробуйте позже.");
                }
            }
            else
            {
                _logger.LogWarning("Model state invalid for registration. Errors: {Errors}",
                    string.Join(", ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)));
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            _logger.LogInformation("User logged out.");
            return RedirectToAction("Index", "Home");
        }

        private IActionResult RedirectToLocal(string? returnUrl)
        {
            if (Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }
        }
    }
}