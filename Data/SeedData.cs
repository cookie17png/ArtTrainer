using Microsoft.AspNetCore.Identity;
using ArtTrainer.Models;
using Microsoft.Extensions.DependencyInjection;

namespace ArtTrainer.Data
{
    public static class SeedData
    {
        public static async Task Initialize(IServiceProvider serviceProvider,
            UserManager<User> userManager, RoleManager<IdentityRole> roleManager)
        {
            // Создаем роли
            var roleNames = new[] { "Admin", "User", "Artist" };

            foreach (var roleName in roleNames)
            {
                var roleExist = await roleManager.RoleExistsAsync(roleName);
                if (!roleExist)
                {
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }

            // Создаем администратора по умолчанию
            var adminEmail = "admin@arttrainer.com";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            if (adminUser == null)
            {
                adminUser = new User
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    DisplayName = "Администратор",
                    EmailConfirmed = true,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                var createPowerUser = await userManager.CreateAsync(adminUser, "Admin123!");
                if (createPowerUser.Succeeded)
                {
                    await userManager.AddToRolesAsync(adminUser, new[] { "Admin", "User", "Artist" });

                    // Создаем профиль администратора
                    using var scope = serviceProvider.CreateScope();
                    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

                    var adminProfile = new UserProfile
                    {
                        UserId = adminUser.Id,
                        Bio = "Администратор системы ArtTrainer",
                        Location = "Могилев, Беларусь",
                        Website = "https://arttrainer.com",
                        PreferredStyle = "digital",
                        PreferredDifficulty = "advanced",
                        ShowProgressPublic = true,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    };

                    context.UserProfiles.Add(adminProfile);
                    await context.SaveChangesAsync();
                }
            }
        }
    }
}