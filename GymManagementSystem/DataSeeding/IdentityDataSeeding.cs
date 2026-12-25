using GymManagementSystemOnline.Entities.Identity;
using Microsoft.AspNetCore.Identity;

namespace GymManagementSystemOnline.DataSeeding
{
    public static class IdentityDataSeeding
    {

        public static async Task SeedIdentityAsync(UserManager<ApplicationUser> userManager
            ,RoleManager<IdentityRole>roleManager
            ,ILogger logger)
        {
            if(!roleManager.Roles.Any())
            {
                await roleManager.CreateAsync(new IdentityRole("SuperAdmin"));
                await roleManager.CreateAsync(new IdentityRole("Admin"));
            }

            if(!userManager.Users.Any())
            {
                var superAdmin = new ApplicationUser()
                {
                    FirstName = "Khaled",
                    LastName = "Ahmed",
                    Email = "Khaled.Ahmed.farouk225@gmail.com",
                    UserName = "Khaled_Ahmed",
                    PhoneNumber = "010708655871",

                };
                var Admin01 = new ApplicationUser()
                {
                    FirstName = "Zyad",
                    LastName = "Ahmed",
                    Email = "Ziad12@gmail.com",
                    UserName = "Ziad_Ahmed",
                    PhoneNumber = "010708155871",

                };
                var Admin02 = new ApplicationUser()
                {
                    FirstName = "Hassan",
                    LastName = "Ahmed",
                    Email = "Hass12@gmail.com",
                    UserName = "Hassan_Ahmed",
                    PhoneNumber = "010708635871",

                };
                var result = await userManager.CreateAsync(superAdmin, "P@ssw0rd");

                if (result.Succeeded)
                    await userManager.AddToRoleAsync(superAdmin, "SuperAdmin");

                var result01 = await userManager.CreateAsync(Admin01, "P@ssw0rd");

                if (result01.Succeeded)
                    await userManager.AddToRoleAsync(Admin01, "Admin");

                var result02 = await userManager.CreateAsync(Admin02, "P@ssw0rd");

                if (result.Succeeded)
                    await userManager.AddToRoleAsync(Admin02, "Admin");

                logger.LogInformation($"Users and Roles Success to Seeded");
            }
        }
    }
}
