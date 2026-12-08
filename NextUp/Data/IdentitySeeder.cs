using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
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

            ApplicationDbContext context = services.GetRequiredService<ApplicationDbContext>();

            ApplicationUser? demo = await userManager.FindByNameAsync(config["DemoAccount:UserName"]!);
            if (demo != null)
            {
                await SeedDemoDataAsync(context, demo.Id);
            }

            ApplicationUser? admin = await userManager.FindByNameAsync(config["AdminAccount:UserName"]!);
            if (admin != null)
            {
                await SeedAdminDataAsync(context, admin.Id);
            }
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

        private static async Task SeedDemoDataAsync(ApplicationDbContext context, string userId)
        {
            if (await context.Tasks.AnyAsync(t => t.UserId == userId))
            {
                return; //Already seeded
            }

            Category school = new Category { Name = "School", ColorHex = "#4C6EF5", UserId = userId };
            Category work = new Category { Name = "Work", ColorHex = "#E8501F", UserId = userId };
            Category personal = new Category { Name = "Personal", ColorHex = "#2FB67C", UserId = userId };
            context.Categories.AddRange(school, work, personal);
            await context.SaveChangesAsync();

            Tag exam = new Tag { Name = "exam", CategoryId = school.Id, UserId = userId };
            Tag homework = new Tag { Name = "homework", CategoryId = school.Id, UserId = userId };
            Tag shift = new Tag { Name = "shift", CategoryId = work.Id, UserId = userId };
            context.Tags.AddRange(exam, homework, shift);
            await context.SaveChangesAsync();

            DateTime today = DateTime.Now.Date;

            TaskItem historyHomework = new TaskItem
            {
                Title = "Do History homework",
                Notes = "",
                DueDateTime = today.AddDays(1).AddHours(18),
                CategoryId = school.Id,
                UserId = userId
            };
            historyHomework.TaskTags.Add(new TaskTag { TagId = homework.Id });

            TaskItem firstShift = new TaskItem
            {
                Title = "Work: first shift",
                Notes = "",
                DueDateTime = today.AddDays(3).AddHours(10),
                CategoryId = work.Id,
                UserId = userId
            };
            firstShift.TaskTags.Add(new TaskTag { TagId = shift.Id });

            TaskItem historyExam = new TaskItem
            {
                Title = "History exam",
                Notes = "",
                DueDateTime = today.AddDays(5).AddHours(9),
                CategoryId = school.Id,
                UserId = userId
            };
            historyExam.TaskTags.Add(new TaskTag { TagId = exam.Id });

            context.Tasks.AddRange(historyHomework, firstShift, historyExam);

            context.ToDos.Add(new ToDo { Title = "Buy milk", CategoryId = personal.Id, UserId = userId });

            await context.SaveChangesAsync();
        }

        private static async Task SeedAdminDataAsync(ApplicationDbContext context, string userId)
        {
            if (await context.Tasks.AnyAsync(t => t.UserId == userId))
            {
                return; //Already seeded
            }

            Category work = new Category { Name = "Work", ColorHex = "#E8501F", UserId = userId };
            Category personal = new Category { Name = "Personal", ColorHex = "#2FB67C", UserId = userId };
            context.Categories.AddRange(work, personal);
            await context.SaveChangesAsync();

            Tag projects = new Tag { Name = "projects", CategoryId = work.Id, UserId = userId };
            Tag shifts = new Tag { Name = "shifts", CategoryId = work.Id, UserId = userId };
            Tag health = new Tag { Name = "health", CategoryId = personal.Id, UserId = userId };
            context.Tags.AddRange(projects, shifts, health);
            await context.SaveChangesAsync();

            DateTime today = DateTime.Now.Date;

            TaskItem finishProject = new TaskItem
            {
                Title = "Finish project",
                Notes = "Deadline: submit before 16:00",
                DueDateTime = today.AddHours(16),
                CategoryId = work.Id,
                UserId = userId
            };
            finishProject.TaskTags.Add(new TaskTag { TagId = projects.Id });

            TaskItem doctor = new TaskItem
            {
                Title = "Go to doctor",
                Notes = "",
                DueDateTime = today.AddDays(2).AddHours(11),
                CategoryId = personal.Id,
                UserId = userId
            };
            doctor.TaskTags.Add(new TaskTag { TagId = health.Id });

            context.Tasks.AddRange(finishProject, doctor);
            await context.SaveChangesAsync();
        }
    }
}
