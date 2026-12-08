using NextUp.Models;
using NextUp.ViewModels.ToDo;

namespace NextUp.Services.Interfaces
{
    public interface IToDoService
    {
        Task<ToDoListViewModel> GetListAsync(string userId, ToDoCompletionFilter completionFilter);
        Task<ToDoFormViewModel?> GetFormAsync(int id, string userId);
        Task CreateAsync(ToDoFormViewModel toDoForm, string userId);
        Task<bool> UpdateAsync(ToDoFormViewModel toDoForm, string userId);
        Task<bool> ToggleAsync(int id, string userId);
        Task<bool> DeleteAsync(int id, string userId);
    }
}
