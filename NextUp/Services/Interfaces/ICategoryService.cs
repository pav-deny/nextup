using NextUp.Models;
using NextUp.ViewModels;

namespace NextUp.Services.Interfaces
{
    public interface ICategoryService
    {
        Task<List<Category>> GetAllAsync(string userId);
        Task<Category?> GetByIdAsync(int id, string userId);
        Task CreateAsync(Category category, string userId);
        Task<bool> UpdateAsync(Category category, string userId);
        Task<bool> DeleteAsync(int id, string userId);
        Task<bool> IsDuplicateAsync(Category category, string userId);
        Task<bool> IsUsableAsync(int categoryId, string userId);
        Task<IEnumerable<CategoryOptionViewModel>> GetCategoryOptionsAsync(string userId);
    }
}
