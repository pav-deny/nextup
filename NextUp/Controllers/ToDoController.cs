using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using NextUp.Models;
using NextUp.Services.Interfaces;
using static NextUp.Common.ErrorMessages;

namespace NextUp.Controllers
{
    [Authorize]
    public class ToDoController : BaseController
    {
        private readonly IToDoService _toDoService;
        private readonly ICategoryService _categoryService;

        public ToDoController(IToDoService toDoService, ICategoryService categoryService)
        {
            _toDoService = toDoService;
            _categoryService = categoryService;
        }

        public async Task<IActionResult> Index()
        {
            await LoadCategoriesAsync();
            List<ToDo> toDos = await _toDoService.GetAlLAsync(UserId);
            return View(toDos);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadCategoriesAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ToDo toDo)
        {
            if (!ModelState.IsValid)
            {
                await LoadCategoriesAsync();
                return View(toDo);
            }

            if (!await _categoryService.IsUsableAsync(toDo.CategoryId, UserId))
            {
                ModelState.AddModelError(nameof(toDo.CategoryId), InvalidCategoryMsg);
                await LoadCategoriesAsync();
                return View(toDo);
            }

            await _toDoService.CreateAsync(toDo, UserId);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            ToDo? toDo = await _toDoService.GetByIdAsync(id, UserId);

            if (toDo == null)
            {
                return NotFound();
            }

            await LoadCategoriesAsync();
            return View(toDo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ToDo toDo)
        {
            if (toDo.Id != id)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                await LoadCategoriesAsync();
                return View(toDo);
            }

            if (!await _categoryService.IsUsableAsync(toDo.CategoryId, UserId))
            {
                ModelState.AddModelError(nameof(toDo.CategoryId), InvalidCategoryMsg);
                await LoadCategoriesAsync();
                return View(toDo);
            }

            bool isUpdated = await _toDoService.UpdateAsync(toDo, UserId);

            if (!isUpdated)
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            ToDo? toDo = await _toDoService.GetByIdAsync(id, UserId);

            if (toDo == null)
            {
                return NotFound();
            }

            await LoadCategoriesAsync();
            return View(toDo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            bool isDeleted = await _toDoService.DeleteAsync(id, UserId);

            if (!isDeleted)
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Toggle(int id)
        {
            bool isToggled = await _toDoService.ToggleAsync(id, UserId);
            
            if (!isToggled)
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task LoadCategoriesAsync()
        {
            List<Category> categories = await _categoryService.GetAllAsync(UserId);
            ViewBag.Categories = new SelectList(categories, "Id", "Name");
        }
    }
}
