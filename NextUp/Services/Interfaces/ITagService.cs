using NextUp.Models;
using NextUp.ViewModels;

namespace NextUp.Services.Interfaces
{
    public interface ITagService
    {
        Task<List<Tag>> GetAllAsync(string userId);
        Task<Tag?> GetByIdAsync(int id, string userId);
        Task CreateAsync(Tag tag, string userId);
        Task<bool> UpdateAsync(Tag tag, string userId);
        Task<bool> DeleteAsync(int id, string userId);
        Task<bool> IsDuplicateAsync(Tag tag, string userId);
        Task<bool> AreUsableAsync(List<int> tagIds, int categoryId, string userId);
        Task<IEnumerable<TagOptionViewModel>> GetTagOptionsAsync(string userId);
    }
}
