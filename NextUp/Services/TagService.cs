using Microsoft.EntityFrameworkCore;
using NextUp.Common;
using NextUp.Data;
using NextUp.Models;
using NextUp.Services.Interfaces;
using NextUp.ViewModels;
using NextUp.ViewModels.Tag;
using static NextUp.Common.ValidationConstants.CommonCategoryConstants;

namespace NextUp.Services
{
    public class TagService : ITagService
    {
        private readonly ApplicationDbContext _context;

        public TagService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task CreateAsync(TagFormViewModel form, string userId)
        {
            Tag tag = new Tag
            {
                Name = form.Name,
                CategoryId = form.CategoryId,
                UserId = userId
            };

            _context.Tags.Add(tag);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> DeleteAsync(int id, string userId)
        {
            Tag? tag = await _context.Tags
                .OwnedBy(userId)
                .Include(t => t.TaskTags)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (tag == null)
            {
                return false;
            }

            _context.TaskTags.RemoveRange(tag.TaskTags);
            _context.Tags.Remove(tag);

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<TagFormViewModel?> GetFormAsync(int id, string userId)
        {
            return await _context.Tags
                .OwnedBy(userId)
                .Where(t => t.Id == id)
                .Select(t => new TagFormViewModel
                {
                    Id = t.Id,
                    Name = t.Name,
                    CategoryId = t.CategoryId
                }).FirstOrDefaultAsync();
        }

        public async Task<TagListViewModel> GetListAsync(string userId)
        {
            List<TagItemViewModel> items = await _context.Tags
                .OwnedBy(userId)
                .OrderBy(t => t.CategoryId != GlobalCategoryId)
                .ThenBy(t => t.Name)
                .Select(t => new TagItemViewModel
                {
                    Id = t.Id,
                    Name = t.Name,
                    CategoryName = t.Category.Name,
                    IsGlobal = t.CategoryId == GlobalCategoryId,
                    TaskCount = t.TaskTags.Count()
                }).ToListAsync();

            return new TagListViewModel { Items = items, };
        }

        public async Task<bool> IsDuplicateAsync(string name, int categoryId, string userId, int? excludeId)
        {
            return await _context.Tags
                .OwnedBy(userId)
                .AnyAsync(t => t.Name == name
                            && t.CategoryId == categoryId
                            && t.Id != excludeId);
        }

        public async Task<bool> UpdateAsync(TagFormViewModel form, string userId)
        {
            Tag? tag = await _context.Tags.FindOwnedAsync(form.Id, userId);

            if (tag == null)
            {
                return false;
            }

            tag.Name = form.Name;
            tag.CategoryId = form.CategoryId;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<TagOptionViewModel>> GetTagOptionsAsync(string userId)
        {
            return await _context.Tags
                .OwnedBy(userId)
                .OrderBy(t => t.Name)
                .Select(t => new TagOptionViewModel
                {
                    Id = t.Id,
                    Name = t.Name,
                    CategoryId = t.CategoryId,
                    IsGlobal = t.CategoryId == GlobalCategoryId
                }).ToListAsync();
        }

        public async Task<bool> AreUsableAsync(List<int> tagIds, int categoryId, string userId)
        {
            List<int> distinct = tagIds.Distinct().ToList();

            int ownedCount = await _context.Tags
                .OwnedBy(userId).CountAsync(t => distinct.Contains(t.Id) && (t.CategoryId == GlobalCategoryId || t.CategoryId == categoryId));

            return ownedCount == distinct.Count;
        }
    }
}
