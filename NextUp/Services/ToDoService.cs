using Azure;
using Microsoft.EntityFrameworkCore;
using NextUp.Common;
using NextUp.Data;
using NextUp.Models;
using NextUp.Services.Interfaces;

namespace NextUp.Services
{
    public class ToDoService : IToDoService
    {
        private readonly ApplicationDbContext _context;

        public ToDoService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task CreateAsync(ToDo toDo, string userId)
        {
            toDo.UserId = userId;
            _context.ToDos.Add(toDo);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> DeleteAsync(int id, string userId)
        {
            ToDo? toDo = await _context.ToDos.FindOwnedAsync<ToDo>(id, userId);

            if (toDo == null)
            {
                return false;
            }

            _context.Remove(toDo);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<ToDo>> GetAlLAsync(string userId)
        {
            return await _context.ToDos.OwnedBy(userId).OrderBy(td => td.CategoryId).ToListAsync();
        }

        public async Task<ToDo> GetByIdAsync(int id, string userId)
        {
            return await _context.ToDos.Include(td => td.Category).FindOwnedAsync(id, userId);
        }

        public async Task<bool> ToggleAsync(int id, string userId)
        {
            ToDo toDo = await _context.ToDos.FindOwnedAsync(id, userId);

            if (toDo == null)
            {
                return false;
            }

            toDo.IsCompleted = !toDo.IsCompleted; //Flips the state of IsCompleted

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateAsync(ToDo toDo, string userId)
        {
            ToDo? existing = await _context.ToDos.FindOwnedAsync<ToDo>(toDo.Id, userId);

            if (existing == null)
            {
                return false;
            }

            existing.Title = toDo.Title;
            existing.CategoryId = toDo.CategoryId;

            await _context.SaveChangesAsync();
            return true;
        }
    }
}
