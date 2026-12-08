using Microsoft.EntityFrameworkCore;
using NextUp.Common;
using NextUp.Data;
using NextUp.Services.Interfaces;
using NextUp.ViewModels;
using NextUp.ViewModels.Dashboard;
using NextUp.ViewModels.ToDo;

namespace NextUp.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly ApplicationDbContext _context;

        public DashboardService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<DashboardViewModel> GetAsync(string userId, string displayName, DateTime? date)
        {
            DateTime now = DateTime.Now;
            DateTime today = now.Date;

            int sinceMonday = ((int)today.DayOfWeek + 6) % 7;
            DateTime weekStart = today.AddDays(-sinceMonday);
            DateTime weekEnd = weekStart.AddDays(7);

            DateTime selected = (date ?? today).Date;

            if (selected < weekStart || selected >= weekEnd)
            {
                selected = today;
            }

            var week = await _context.Tasks
                .OwnedBy(userId)
                .Where(t => t.DueDateTime >= weekStart && t.DueDateTime < weekEnd)
                .OrderBy(t => t.DueDateTime)
                .Select(t => new
                {
                    t.Title,
                    t.DueDateTime,
                    CategoryName = t.Category.Name,
                    CategoryColor = t.Category.ColorHex
                }).ToListAsync();

            var soon = await _context.Tasks
                .OwnedBy(userId)
                .Where(t => t.DueDateTime >= today && t.DueDateTime < today.AddDays(2))
                .Select(t => new
                {
                    t.DueDateTime,
                    CategoryName = t.Category.Name,
                    CategoryColor = t.Category.ColorHex
                }).ToListAsync();

            DashboardNextViewModel? next = await _context.Tasks
                .OwnedBy(userId)
                .Where(t => t.DueDateTime >= now)
                .OrderBy(t => t.DueDateTime)
                .Select(t => new DashboardNextViewModel
                {
                    Title = t.Title,
                    DueDateTime = t.DueDateTime,
                    CategoryColor = t.Category.ColorHex
                }).FirstOrDefaultAsync();

            int total = await _context.ToDos.OwnedBy(userId).CountAsync();
            int done = await _context.ToDos.OwnedBy(userId).CountAsync(td => td.IsCompleted);

            List<ToDoItemViewModel> openToDos = await _context.ToDos
                .OwnedBy(userId)
                .Where(td => !td.IsCompleted)
                .OrderBy(td => td.CreatedDate)
                .Take(4)
                .Select(td => new ToDoItemViewModel
                {
                    Id = td.Id,
                    Title = td.Title,
                    IsCompleted = td.IsCompleted,
                    CategoryName = td.Category.Name,
                    CategoryColor = td.Category.ColorHex
                }).ToListAsync();

            List<DashboardDayViewModel> days = Enumerable.Range(0, 7)
                .Select(i =>
                {
                    DateTime day = weekStart.AddDays(i);
                    return new DashboardDayViewModel
                    {
                        Date = day,
                        IsToday = day == today,
                        IsSelected = day == selected,
                        CategoryColors = week
                            .Where(t => t.DueDateTime.Date == day)
                            .Select(t => t.CategoryColor)
                            .Distinct()
                            .ToList()
                    };
                }).ToList();

            List<DashboardTaskViewModel> selectedDayTasks = week
                .Where(t => t.DueDateTime.Date == selected)
                .Select(t => new DashboardTaskViewModel
                {
                    Title = t.Title,
                    DueDateTime = t.DueDateTime,
                    CategoryName = t.CategoryName,
                    CategoryColor = t.CategoryColor
                }).ToList();

            List<CategoryCountViewModel> workload = CountByCategory(
               week.Select(t => (t.CategoryName, t.CategoryColor)))
                    .OrderByDescending(c => c.Count)
                    .ToList();

            return new DashboardViewModel
            {
                DisplayName = displayName,
                TodayByCategory = CountByCategory(soon
                    .Where(t => t.DueDateTime.Date == today)
                    .Select(t => (t.CategoryName, t.CategoryColor))),
                TomorrowByCategory = CountByCategory(soon
                    .Where(t => t.DueDateTime.Date == today.AddDays(1))
                    .Select(t => (t.CategoryName, t.CategoryColor))),
                Next = next,
                SelectedDate = selected,
                Days = days,
                SelectedDayTasks = selectedDayTasks,
                DoneCount = done,
                TotalCount = total,
                OpenToDos = openToDos,
                Workload = workload
            };
        }

        private static List<CategoryCountViewModel> CountByCategory(IEnumerable<(string Name, string Color)> items)
        {
            return items
            .GroupBy(i => new { i.Name, i.Color })
            .Select(g => new CategoryCountViewModel
            {
                CategoryName = g.Key.Name,
                CategoryColor = g.Key.Color,
                Count = g.Count()
            })
            .ToList();
        }
    }
}
