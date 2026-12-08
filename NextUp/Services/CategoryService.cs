using Microsoft.EntityFrameworkCore;
using NextUp.Common;
using NextUp.Data;
using NextUp.Models;
using NextUp.Services.Interfaces;
using NextUp.ViewModels;
using NextUp.ViewModels.Category;
using static NextUp.Common.OwnershipExtensions;
using static NextUp.Common.ValidationConstants.CommonCategoryConstants;

namespace NextUp.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ApplicationDbContext _context;

        public CategoryService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task CreateAsync(CategoryFormViewModel form, string userId)
        {
            Category category = new Category
            {
                Name = form.Name.Trim(),
                ColorHex = form.Color,
                UserId = userId
            };

            _context.Categories.Add(category);
            await _context.SaveChangesAsync();
        }

        public async Task<DeleteResult> DeleteAsync(int id, string userId)
        {
            if (id == GlobalCategoryId)
            {
                return DeleteResult.Protected;
            }

            Category? category = await _context.Categories.FindOwnedAsync(id, userId);

            if (category == null)
            {
                return DeleteResult.NotFound;
            }


            List<TaskTag> taskTags =await _context.TaskTags
                .Where(tt => tt.Task.CategoryId == id || tt.Tag.CategoryId == id)
                .ToListAsync();

            List<TaskItem> taskItems =await _context.Tasks
                .Where(t => t.CategoryId == id && t.UserId == userId)
                .ToListAsync();

            List<ToDo> toDos = await _context.ToDos
                .Where(td => td.CategoryId == id && td.UserId == userId)
                .ToListAsync();

            List<Tag> tags = await _context.Tags
                .Where(t => t.CategoryId == id && t.UserId == userId)
                .ToListAsync();

            _context.TaskTags.RemoveRange(taskTags);
            _context.Tasks.RemoveRange(taskItems);
            _context.ToDos.RemoveRange(toDos);
            _context.Tags.RemoveRange(tags);

            _context.Categories.Remove(category);

            await _context.SaveChangesAsync();
            return DeleteResult.Deleted;
        }

        public async Task<CategoryListViewModel> GetAllAsync(string userId)
        {
            List<CategoryItemViewModel> items = await _context.Categories
                .OwnedByOrShared(userId)
                .OrderBy(c => c.Id != GlobalCategoryId)
                .ThenBy(c => c.Name)
                .Select(c => new CategoryItemViewModel
                { 
                    Id = c.Id,
                    Name = c.Name,
                    Color = c.ColorHex,
                    IsGlobal = c.Id == GlobalCategoryId,
                    TaskCount = _context.Tasks.Count(t => t.CategoryId == c.Id && t.UserId == userId)
                }).ToListAsync();

            return new CategoryListViewModel { Items = items };
        }

        public async Task<CategoryFormViewModel?> GetFormAsync(int id, string userId)
        {
            if (id == GlobalCategoryId)
            {
                return null;
            }

            return await _context.Categories
                .OwnedBy(userId)
                .Where(c => c.Id == id)
                .Select(c => new CategoryFormViewModel
                { 
                    Id = c.Id,
                    Name = c.Name,
                    Color = c.ColorHex
                }).FirstOrDefaultAsync();
        }

        public async Task<CategoryDeleteViewModel?> GetDeleteAsync(int id, string userId)
        {
            if (id == GlobalCategoryId)
            {
                return null;
            }

            return await _context.Categories
                .OwnedBy(userId)
                .Where(c => c.Id == id)
                .Select(c => new CategoryDeleteViewModel
                {
                    Id = c.Id,
                    Name = c.Name,
                    TaskCount = _context.Tasks.Count(t => t.CategoryId == c.Id && t.UserId == userId),
                    ToDoCount = _context.ToDos.Count(td => td.CategoryId == c.Id && td.UserId == userId),
                    TagCount = _context.Tags.Count(tg => tg.CategoryId == c.Id && tg.UserId == userId)
                })
                .FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<CategoryOptionViewModel>> GetCategoryOptionsAsync(string userId)
        {
            return await _context.Categories
                .OwnedByOrShared(userId)
                .OrderBy(c => c.Id != GlobalCategoryId)
                .ThenBy(c => c.Name)
                .Select(c => new CategoryOptionViewModel
                {
                    Id = c.Id,
                    Name = c.Name
                }).ToListAsync();
        }

        public async Task<bool> IsDuplicateAsync(Category category, string userId)
        {
            return await _context.Categories.
                OwnedByOrShared(userId)
                .AnyAsync(c => c.Name == category.Name && c.Id != category.Id);
        }

        public async Task<bool> IsUsableAsync(int categoryId, string userId)
        {
            return await _context.Categories.OwnedByOrShared(userId).AnyAsync(c => c.Id == categoryId);
        }

        public async Task<bool> UpdateAsync(CategoryFormViewModel form, string userId)
        {
            if (form.Id == GlobalCategoryId)
            {
                return false;
            }
            
            Category? category = await _context.Categories.FindOwnedAsync(form.Id, userId);

            if (category == null)
            {
                return false;
            }

            category.Name = form.Name;
            category.ColorHex = form.Color;

            await _context.SaveChangesAsync();
            return true;
        }
    }
}
