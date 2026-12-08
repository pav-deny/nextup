using Microsoft.EntityFrameworkCore;
using NextUp.Common;
using NextUp.Data;
using NextUp.Models;
using NextUp.Services.Interfaces;
using NextUp.ViewModels.TaskItem;

namespace NextUp.Services
{
    public class TaskService : ITaskService
    {
        private readonly ApplicationDbContext _context;

        public TaskService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task CreateAsync(TaskFormViewModel form, string userId)
        {
            TaskItem task = new TaskItem
            {
                Title = form.Title,
                Notes = form.Notes,
                DueDateTime = form.DueDateTime!.Value,
                CategoryId = form.CategoryId,
                UserId = userId
            };

            foreach (int tagId in form.SelectedTagIds.Distinct())
            {
                task.TaskTags.Add(new TaskTag { TagId = tagId });
            }

            _context.Tasks.Add(task);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> DeleteAsync(int id, string userId)
        {
            TaskItem? task = await _context.Tasks.FindOwnedAsync(id, userId);

            if (task == null)
            {
                return false;
            }

            _context.Tasks.Remove(task);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<TaskListViewModel> GetListAsync(string userId, string? search, int? categoryId, int? tagId, TaskDueFilter dueFilter, int page, int pageSize)
        {
            IQueryable<TaskItem> query = _context.Tasks.OwnedBy(userId);

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(t => t.Title.Contains(search));
            }

            if (categoryId.HasValue)
            { 
                query = query.Where(t => t.CategoryId == categoryId.Value);
            }

            if (tagId.HasValue)
            {
                query = query.Where(t => t.TaskTags.Any(tt => tt.TagId == tagId.Value));
            }

            if (dueFilter == TaskDueFilter.Upcoming)
            {
                query = query.Where(t => t.DueDateTime >= DateTime.Now);
            }
            else if (dueFilter == TaskDueFilter.Passed)
            {
                query = query.Where(t => t.DueDateTime <  DateTime.Now);
            }

            int totalItems = await query.CountAsync();
            int totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);
            page = Math.Clamp(page, 1, Math.Max(totalPages, 1));

            List<TaskItemViewModel> items = await query
                .OrderBy(t => t.DueDateTime)
                .ThenBy(t => t.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(t => new TaskItemViewModel
                {
                    Id = t.Id,
                    Title = t.Title,
                    DueDateTime = t.DueDateTime,
                    CategoryName = t.Category.Name,
                    CategoryColor = t.Category.ColorHex,
                    TagNames = t.TaskTags.Select(tt => tt.Tag.Name).ToList()
                }).ToListAsync();

            return new TaskListViewModel
            {
                Items = items,
                Search = search,
                CategoryId = categoryId,
                TagId = tagId,
                DueFilter = dueFilter,
                CurrentPage = page,
                PageSize = pageSize,
                TotalItems = totalItems
            };
        }

        public async Task<TaskFormViewModel?> GetFormAsync(int id, string userId)
        {
           return await _context.Tasks
                .OwnedBy(userId)
                .Where(t => t.Id == id)
                .Select(t => new TaskFormViewModel
                { 
                    Id = t.Id,
                    Title = t.Title,
                    Notes = t.Notes,
                    DueDateTime = t.DueDateTime,
                    CategoryId = t.CategoryId,
                    SelectedTagIds = t.TaskTags.Select(tt => tt.TagId).ToList()
                }).FirstOrDefaultAsync();
        }

        public async Task<bool> UpdateAsync(TaskFormViewModel form,  string userId)
        {
            TaskItem? task = await _context.Tasks
                .OwnedBy(userId)
                .Include(t => t.TaskTags)
                .FirstOrDefaultAsync(t => t.Id == form.Id);
            
            if (task == null)
            {
                return false;
            }

            task.Title = form.Title;
            task.Notes = form.Notes;
            task.DueDateTime = form.DueDateTime!.Value;
            task.CategoryId = form.CategoryId;

            List<int> selected = form.SelectedTagIds.Distinct().ToList();

            List<TaskTag> removed = task.TaskTags.Where(tt => !selected.Contains(tt.TagId)).ToList();
            _context.TaskTags.RemoveRange(removed);

            HashSet<int> existing = task.TaskTags.Select(tt => tt.TagId).ToHashSet();

            foreach (int tagId in selected.Where(id => !existing.Contains(id)))
            { 
                task.TaskTags.Add(new TaskTag { TagId = tagId });
            }

            await _context.SaveChangesAsync();
            return true;
        }
    }
}
