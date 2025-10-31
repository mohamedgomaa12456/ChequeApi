using Microsoft.AspNetCore.Identity;
using ChequeApi.Models;

namespace ChequeApi.Data
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            // 1️⃣ إنشاء الأدوار
            string[] roles = { "Admin1", "Admin2", "User1", "User2" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole(role));
            }

            // 2️⃣ إنشاء المستخدمين
            await CreateUserIfNotExists(userManager, "ahmed", "Admin1", "Ahmed123@");
            await CreateUserIfNotExists(userManager, "hesham", "Admin2", "Admin@123");
            await CreateUserIfNotExists(userManager, "marwa", "User1", "Marwa1@23");
            await CreateUserIfNotExists(userManager, "layla", "User2", "Layla12@3");
        }

        private static async Task CreateUserIfNotExists(UserManager<ApplicationUser> userManager, string email, string role, string password)
        {
            var user = await userManager.FindByEmailAsync(email);
            if (user == null)
            {
                var newUser = new ApplicationUser
                {
                    UserName = email,
                    Email = email,
                    EmailConfirmed = true,
                    FullName = email.Split('@')[0]
                };

                var result = await userManager.CreateAsync(newUser, password);
                if (result.Succeeded)
                    await userManager.AddToRoleAsync(newUser, role);
            }
        }
    }
}
