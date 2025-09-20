using Microsoft.AspNetCore.Identity;
using MySocialApp.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace MySocialApp.Data
{
    public static class DbInitializer
    {
        public static async Task InitializeAsync(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            string[] roles = new[] { "User", "Moderator", "Admin" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    var result = await roleManager.CreateAsync(new IdentityRole(role));
                    if (!result.Succeeded)
                        throw new Exception($"Ошибка при создании роли {role}: {string.Join(", ", result.Errors.Select(e => e.Description))}");
                }
            }

            string adminEmail = "admin@example.com";
            var admin = await userManager.FindByEmailAsync(adminEmail);
            if (admin == null)
            {
                admin = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true
                };

                var createAdminResult = await userManager.CreateAsync(admin, "Admin123!");
                if (!createAdminResult.Succeeded)
                    throw new Exception($"Ошибка при создании администратора: {string.Join(", ", createAdminResult.Errors.Select(e => e.Description))}");

                var addRoleResult = await userManager.AddToRoleAsync(admin, "Admin");
                if (!addRoleResult.Succeeded)
                    throw new Exception($"Ошибка при добавлении роли Admin: {string.Join(", ", addRoleResult.Errors.Select(e => e.Description))}");
            }
        }
    }
}
