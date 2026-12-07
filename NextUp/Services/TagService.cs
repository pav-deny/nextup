using Microsoft.EntityFrameworkCore;
using NextUp.Common;
using NextUp.Data;
using NextUp.Models;
using NextUp.Services.Interfaces;
using NextUp.ViewModels;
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

        public async Task CreateAsync(Tag tag, string userId)
        {
            tag.UserId = userId;
            _context.Tags.Add(tag);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> DeleteAsync(int id, string userId)
        {
            Tag? tag = await _context.Tags.FindOwnedAsync(id, userId);

            if (tag == null)
            {
                return false;
            }

            _context.Tags.Remove(tag);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<Tag?> GetByIdAsync(int id, string userId)
        {
            return await _context.Tags.Include(t => t.Category).FindOwnedAsync(id, userId);
        }

        public async Task<List<Tag>> GetAllAsync(string userId)
        {
            return await _context.Tags.OwnedBy(userId).OrderBy(t => t.CategoryId).ToListAsync();
        }

        public async Task<bool> IsDuplicateAsync(Tag tag, string userId)
        {
            return await _context.Tags.OwnedBy(userId).AnyAsync(t => t.Name == tag.Name && t.CategoryId == tag.CategoryId && t.Id != tag.Id);
            //Duplicate tags are tags that have the same name and are in the same category
        }

        public async Task<bool> UpdateAsync(Tag tag, string userId)
        {
            Tag? existing = await _context.Tags.FindOwnedAsync<Tag>(tag.Id, userId);

            if (existing == null)
            {
                return false;
            }

            existing.Name = tag.Name;
            existing.CategoryId = tag.CategoryId;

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
