using Microsoft.AspNetCore.Identity;
using NextUp.Common;

namespace NextUp.Data
{
    public static class IdentitySeeder
    {
        public static async Task SeedAsync(IServiceProvider services)
        {
            RoleManager<IdentityRole> roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

            foreach (string name in new[] {RoleNames.User, RoleNames.Admin})
            {
                if (!await roleManager.RoleExistsAsync(name))
                {
                    await roleManager.CreateAsync(new IdentityRole(name));
                }
            }
        }
    }
}
