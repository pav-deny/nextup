using NextUp.Models;

namespace NextUp.Services.Interfaces
{
    public interface ITaskService
    {
        Task<List<TaskItem>> GetAllAsync(string userId);
        Task<TaskItem?> GetByIdAsync(int id, string userId);
        Task CreateAsync(TaskItem task, List<int>? tagIds, string userId);
        Task<bool> UpdateAsync(TaskItem task, List<int>? tagIds, string userId);
        Task<bool> DeleteAsync(int id, string userId);
    }
}
