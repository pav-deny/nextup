using NextUp.Models;
using NextUp.ViewModels;
using NextUp.ViewModels.Tag;

namespace NextUp.Services.Interfaces
{
    public interface ITagService
    {
        Task<TagListViewModel> GetListAsync(string userId);
        Task<TagFormViewModel?> GetFormAsync(int id, string userId);
        Task CreateAsync(TagFormViewModel form, string userId);
        Task<bool> UpdateAsync(TagFormViewModel form, string userId);
        Task<bool> DeleteAsync(int id, string userId);
        Task<bool> IsDuplicateAsync(string name, int categoryId, string userId, int? excludeId);
        Task<bool> AreUsableAsync(List<int> tagIds, int categoryId, string userId);
        Task<IEnumerable<TagOptionViewModel>> GetTagOptionsAsync(string userId);
    }
}
