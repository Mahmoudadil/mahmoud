using Microsoft.AspNetCore.Identity;
using UserService.Models;

namespace UserService.Database
{
    public class DbInitializer
    {
        public static async Task SeedAdminAsync(UserManager<ApplicationUser> userManager)
        {
            var adminEmail = "abdallh@gmail.com";

            var existingUser = await userManager.FindByEmailAsync(adminEmail);
            if (existingUser != null)
                return;

            var admin = new ApplicationUser
            {
                FullName = "Abdallh Alkomy",
                Email = adminEmail,
                UserName = adminEmail,
                EmailConfirmed = true
            };

            await userManager.CreateAsync(admin, "Abdallh@123");

            await userManager.AddToRoleAsync(admin, "Admin");
        }
        public static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager)
        {
            if (!await roleManager.RoleExistsAsync("Admin"))
            {
                await roleManager.CreateAsync(new IdentityRole("Admin"));
                await roleManager.CreateAsync(new IdentityRole("Customer"));
            }
        }
    }
}
