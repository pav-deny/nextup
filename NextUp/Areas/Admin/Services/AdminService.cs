using Microsoft.EntityFrameworkCore;
using NextUp.Areas.Admin.Services.Interfaces;
using NextUp.Areas.Admin.ViewModels;
using NextUp.Data;

namespace NextUp.Areas.Admin.Services
{
    public class AdminService : IAdminService
    {
        private readonly ApplicationDbContext _context;

        public AdminService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<AdminStatsViewModel> GetStatsAsync()
        {
            AdminStatsViewModel stats = new AdminStatsViewModel
            {
                UserCount = await _context.Users.CountAsync(),
                TaskCount = await _context.Tasks.CountAsync(),
                ToDoCount = await _context.ToDos.CountAsync(),
                CategoryCount = await _context.Categories.CountAsync(),
                TagCount = await _context.Tags.CountAsync()
            };

            stats.TopUsers = await _context.Users
                .Select(u => new AdminUserStatsViewModel
                {
                    UserName = u.UserName!,
                    TaskCount = _context.Tasks.Count(t => t.UserId == u.Id),
                    ToDoCount = _context.ToDos.Count(td => td.UserId == u.Id)
                })
                .OrderByDescending(u => u.TaskCount)
                .ThenByDescending(u => u.ToDoCount)
                .ThenBy(u => u.UserName)
                .Take(5)
                .ToListAsync();

            return stats;
        }
    }
}
