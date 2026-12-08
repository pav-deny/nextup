using NextUp.Models;
using NextUp.ViewModels.TaskItem;

namespace NextUp.Services.Interfaces
{
    public interface ITaskService
    {
        Task<TaskListViewModel> GetListAsync(string userId, string? search, int? categoryId, int? tagId, TaskDueFilter dueFilter, int page, int pageSize);
        Task<TaskFormViewModel?> GetFormAsync(int id, string userId);
        Task CreateAsync(TaskFormViewModel form, string userId);
        Task<bool> UpdateAsync(TaskFormViewModel form, string userId);
        Task<bool> DeleteAsync(int id, string userId);
    }
}
