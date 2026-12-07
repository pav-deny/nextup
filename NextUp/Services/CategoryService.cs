using Microsoft.EntityFrameworkCore;
using NextUp.Common;
using NextUp.Data;
using NextUp.Models;
using NextUp.Services.Interfaces;
using NextUp.ViewModels;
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

        public async Task CreateAsync(Category category, string userId)
        {
            category.UserId = userId;
            _context.Categories.Add(category);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> DeleteAsync(int id, string userId)
        {
            if (id == GlobalCategoryId)
            {
                return false;
            }

            Category? category = await _context.Categories.FindOwnedAsync(id, userId);

            if (category == null)
            {
                return false;
            }

            //Removes the category's tags, because the DbContext doesn't allow their Cascade deletion 
            List<Tag> tags = await _context.Tags.Where(t => t.CategoryId == category.Id).ToListAsync();
            _context.Tags.RemoveRange(tags); 

            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<Category>> GetAllAsync(string userId)
        {
            return await _context.Categories
                .OwnedByOrShared(userId)
                .OrderBy(c => c.Id)
                .ToListAsync();
        }

        public async Task<Category?> GetByIdAsync(int id, string userId)
        {
            return await _context.Categories.FindOwnedOrSharedAsync(id, userId);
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
            return await _context.Categories.OwnedByOrShared(userId).AnyAsync(c => c.Name == category.Name && c.Id != category.Id);
        }

        public async Task<bool> IsUsableAsync(int categoryId, string userId)
        {
            return await _context.Categories.OwnedByOrShared(userId).AnyAsync(c => c.Id == categoryId);
        }

        public async Task<bool> UpdateAsync(Category category, string userId)
        {
            Category? existing = await _context.Categories.FindOwnedAsync(category.Id, userId);

            if (existing == null)
            {
                return false;
            }

            existing.Name = category.Name;
            existing.ColorHex = category.ColorHex;

            await _context.SaveChangesAsync();
            return true;
        }
    }
}
