using NextUp.Common;
using NextUp.ViewModels;
using NextUp.ViewModels.Category;

namespace NextUp.Services.Interfaces
{
    public interface ICategoryService
    {
        Task<CategoryListViewModel> GetListAsync(string userId);
        Task<CategoryFormViewModel?> GetFormAsync(int id, string userId);
        Task<CategoryDeleteViewModel?> GetDeleteAsync (int id, string userId);
        Task CreateAsync(CategoryFormViewModel form, string userId);
        Task<bool> UpdateAsync(CategoryFormViewModel form, string userId);
        Task<DeleteResult> DeleteAsync(int id, string userId);
        Task<bool> IsDuplicateAsync(string name, string userId, int? excludeId);
        Task<bool> IsUsableAsync(int categoryId, string userId);
        Task<IEnumerable<CategoryOptionViewModel>> GetCategoryOptionsAsync(string userId);
    }
}
