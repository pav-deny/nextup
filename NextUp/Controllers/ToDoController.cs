using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NextUp.Services.Interfaces;
using NextUp.ViewModels.ToDo;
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

        public async Task<IActionResult> Index(ToDoCompletionFilter completionFilter = ToDoCompletionFilter.Open)
        {
            ToDoListViewModel model = await _toDoService.GetListAsync(UserId, completionFilter);
            model.Form.Categories = await _categoryService.GetCategoryOptionsAsync(UserId);
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ToDoFormViewModel form = new ToDoFormViewModel
            {
                Categories = await _categoryService.GetCategoryOptionsAsync(UserId)
            };

            return View(form);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ToDoFormViewModel form)
        {
            if (!await _categoryService.IsUsableAsync(form.CategoryId, UserId))
            {
                ModelState.AddModelError(nameof(form.CategoryId), InvalidCategoryMsg);
            }

            if (!ModelState.IsValid)
            {
                ToDoListViewModel model = await _toDoService.GetListAsync(UserId, ToDoCompletionFilter.Open);
                model.Form = form;
                model.Form.Categories = await _categoryService.GetCategoryOptionsAsync(UserId);
                return View("Index", model);
            }

            await _toDoService.CreateAsync(form, UserId);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            ToDoFormViewModel? form = await _toDoService.GetFormAsync(id, UserId);

            if (form == null)
            {
                return NotFound();
            }

            form.Categories = await _categoryService.GetCategoryOptionsAsync(UserId);
            return View(form);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ToDoFormViewModel form)
        {
            if (form.Id != id)
            {
                return BadRequest();
            }

            if (!await _categoryService.IsUsableAsync(form.CategoryId, UserId))
            {
                ModelState.AddModelError(nameof(form.CategoryId), InvalidCategoryMsg);
            }

            if (!ModelState.IsValid)
            {
                form.Categories = await _categoryService.GetCategoryOptionsAsync(UserId);
                return View(form);
            }

            bool isUpdated = await _toDoService.UpdateAsync(form, UserId);

            if (!isUpdated)
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            ToDoFormViewModel? form = await _toDoService.GetFormAsync(id, UserId);

            if (form == null)
            {
                return NotFound();
            }

            return View(form);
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
        public async Task<IActionResult> Toggle(int id, ToDoCompletionFilter completionFilter = ToDoCompletionFilter.Open)
        {
            bool isToggled = await _toDoService.ToggleAsync(id, UserId);

            if (!isToggled)
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Index), new { completionFilter });
        }
    }
}
