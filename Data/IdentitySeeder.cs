using Microsoft.AspNetCore.Identity;
using NextUp.Common;
using NextUp.Models;

namespace NextUp.Data
{
    public static class IdentitySeeder
    {
        public static async Task SeedAsync(IServiceProvider services, IConfiguration config)
        {
            RoleManager<IdentityRole> roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

            foreach (string name in new[] {RoleNames.User, RoleNames.Admin})
            {
                if (!await roleManager.RoleExistsAsync(name))
                {
                    await roleManager.CreateAsync(new IdentityRole(name));
                }
            }

            UserManager<ApplicationUser> userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

            await SeedUserAsync(
                userManager,
                config["AdminAccount:UserName"],
                config["AdminAccount:Password"],
                RoleNames.Admin);

            await SeedUserAsync(
                userManager,
                config["DemoAccount:UserName"],
                config["DemoAccount:Password"],
                RoleNames.User);
        }

        public static async Task SeedUserAsync(UserManager<ApplicationUser> userManager, string userName, string password, string role)
        {
            if (await userManager.FindByNameAsync(userName) != null)
            {
                return;
            }

            ApplicationUser user = new ApplicationUser { UserName = userName };
            IdentityResult result = await userManager.CreateAsync(user, password);

            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(user, role);
            }
        }
    }
}
