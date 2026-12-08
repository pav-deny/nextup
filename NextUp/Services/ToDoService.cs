using Microsoft.EntityFrameworkCore;
using NextUp.Common;
using NextUp.Data;
using NextUp.Models;
using NextUp.Services.Interfaces;
using NextUp.ViewModels;
using NextUp.ViewModels.ToDo;
using static NextUp.Common.ValidationConstants.CommonCategoryConstants;

namespace NextUp.Services
{
    public class ToDoService : IToDoService
    {
        private readonly ApplicationDbContext _context;

        public ToDoService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task CreateAsync(ToDoFormViewModel toDoForm, string userId)
        {
            ToDo toDo = new ToDo
            {
                Title = toDoForm.Title,
                CategoryId = toDoForm.CategoryId,
                UserId = userId,
                CreatedDate = DateTime.UtcNow,
                IsCompleted = false,
            };

            _context.ToDos.Add(toDo);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> DeleteAsync(int id, string userId)
        {
            ToDo? toDo = await _context.ToDos.FindOwnedAsync(id, userId);

            if (toDo == null)
            {
                return false;
            }

            _context.Remove(toDo);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<ToDoListViewModel> GetListAsync(string userId, ToDoCompletionFilter completionFilter)
        {
            IQueryable<ToDo> query = _context.ToDos.OwnedBy(userId);

            int total = await query.CountAsync();
            int completed = await query.CountAsync(td => td.IsCompleted);

            if (completionFilter == ToDoCompletionFilter.Open)
            {
                query = query.Where(td => !td.IsCompleted);
            }

            if (completionFilter == ToDoCompletionFilter.Done)
            {
                query = query.Where(td => td.IsCompleted);
            }

            List<ToDoItemViewModel> items = await query
                .OrderByDescending(td => td.CreatedDate)
                .Select(td => new ToDoItemViewModel
                {
                    Id = td.Id,
                    Title = td.Title,
                    IsCompleted = td.IsCompleted,
                    CategoryName = td.Category.Name,
                    CategoryColor = td.Category.ColorHex
                }).ToListAsync();

            List<CategoryCountViewModel> openByCategory = await _context.ToDos
                .OwnedBy(userId)
                .Where(td => !td.IsCompleted)
                .GroupBy(td => new { td.CategoryId, td.Category.Name, td.Category.ColorHex })
                .OrderBy(g => g.Key.CategoryId != GlobalCategoryId)
                .ThenBy(g => g.Key.Name)
                .Select(g => new CategoryCountViewModel
                {
                    CategoryName = g.Key.Name,
                    CategoryColor = g.Key.ColorHex,
                    Count = g.Count()
                }).ToListAsync();

            return new ToDoListViewModel
            {
                Items = items,
                CompletionFilter = completionFilter,
                TotalCount = total,
                DoneCount = completed,
                OpenByCategory = openByCategory
            };
        }

        public async Task<ToDoFormViewModel?> GetFormAsync(int id, string userId)
        {
            ToDo? toDo = await _context.ToDos.FindOwnedAsync(id, userId);

            if (toDo == null)
            {
                return null;
            }

            return new ToDoFormViewModel
            {
                Id = toDo.Id,
                Title = toDo.Title,
                CategoryId = toDo.CategoryId
            };
        }

        public async Task<bool> ToggleAsync(int id, string userId)
        {
            ToDo? toDo = await _context.ToDos.FindOwnedAsync(id, userId);

            if (toDo == null)
            {
                return false;
            }

            toDo.IsCompleted = !toDo.IsCompleted; //Flips the state of IsCompleted

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateAsync(ToDoFormViewModel toDoForm, string userId)
        {
            ToDo? toDo = await _context.ToDos.FindOwnedAsync(toDoForm.Id, userId);

            if (toDo == null)
            {
                return false;
            }

            toDo.Title = toDoForm.Title;
            toDo.CategoryId = toDoForm.CategoryId;

            await _context.SaveChangesAsync();
            return true;
        }
    }
}
