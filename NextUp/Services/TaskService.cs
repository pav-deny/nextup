using Microsoft.EntityFrameworkCore;
using NextUp.Common;
using NextUp.Data;
using NextUp.Models;
using NextUp.Services.Interfaces;
using static NextUp.Common.ValidationConstants.CommonCategoryConstants;

namespace NextUp.Services
{
    public class TaskService : ITaskService
    {
        private readonly ApplicationDbContext _context;

        public TaskService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task CreateAsync(TaskItem task, List<int>? tagIds, string userId)
        {
            List<Tag> tags = await GetTaskTagsAsync(task, tagIds, userId);

            foreach (Tag tag in tags)
            {
                task.TaskTags.Add(new TaskTag { TagId = tag.Id });
            }

            task.EditedOn = task.CreatedOn; //At first EditedOn is the same as CreatedOn

            task.UserId = userId;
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

        public async Task<List<TaskItem>> GetAllAsync(string userId)
        {
            return await _context.Tasks.Include(t => t.Category)
                .Include(t => t.TaskTags)
                .ThenInclude(tt => tt.Tag)
                .OwnedBy(userId)
                .ToListAsync();
        }

        public async Task<TaskItem?> GetByIdAsync(int id, string userId)
        {
            return await _context.Tasks.Include(t => t.Category)
                    .Include(t => t.TaskTags)
                    .ThenInclude(tt => tt.Tag)
                    .FindOwnedAsync(id, userId);
        }

        public async Task<bool> UpdateAsync(TaskItem task, List<int>? tagIds, string userId)
        {
            TaskItem? originalTask = await _context.Tasks
                .Include(t => t.TaskTags)
                .FindOwnedAsync(task.Id, userId);

            if (originalTask == null)
            {
                return false;
            }

            _context.TaskTags.RemoveRange(originalTask.TaskTags);

            List<Tag> tags = await GetTaskTagsAsync(task, tagIds, userId);

            foreach (Tag tag in tags)
            {
                originalTask.TaskTags.Add(new TaskTag { TagId = tag.Id });
            }

            originalTask.EditedOn = DateTime.UtcNow;
            originalTask.Title = task.Title;
            originalTask.Notes = task.Notes;
            originalTask.DueDateTime = task.DueDateTime;
            originalTask.CategoryId = task.CategoryId;

            await _context.SaveChangesAsync();
            return true;
        }

        private async Task<List<Tag>> GetTaskTagsAsync(TaskItem task, List<int>? tagIds, string userId)
        {
            tagIds ??= new List<int>();  //If tagIds are null make them an empty list

            List<Tag> tags = await _context.Tags
                .Where(t => tagIds.Contains(t.Id) && (t.CategoryId == task.CategoryId || t.CategoryId == GlobalCategoryId))
                .OwnedBy(userId)
                .ToListAsync();

            return tags;
        }
    }
}
