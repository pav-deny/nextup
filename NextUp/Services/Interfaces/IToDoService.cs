using NextUp.Models;

namespace NextUp.Services.Interfaces
{
    public interface IToDoService
    {
        Task<List<ToDo>> GetAlLAsync(string userId);
        Task<ToDo> GetByIdAsync(int id, string userId);
        Task CreateAsync(ToDo toDo, string userId);
        Task<bool> UpdateAsync(ToDo toDo, string userId);
        Task ToggleAsync(int id, string userId);
        Task<bool> DeleteAsync(int id, string userId);
    }
}
