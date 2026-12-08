using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NextUp.Services.Interfaces;
using NextUp.ViewModels.TaskItem;
using static NextUp.Common.ErrorMessages;

namespace NextUp.Controllers
{
    [Authorize]
    public class TaskController : BaseController
    {
        private readonly ITaskService _taskService;
        private readonly ICategoryService _categoryService;
        private readonly ITagService _tagService;
        private const int PageSize = 10;

        public TaskController(ITaskService taskService, ICategoryService categoryService, ITagService tagService)
        {
            _taskService = taskService;
            _categoryService = categoryService;
            _tagService = tagService;
        }

        public async Task<IActionResult> Index(string? search, int? categoryId, int? tagId, TaskDueFilter dueFilter = TaskDueFilter.Upcoming, int page = 1)
        {
            TaskListViewModel model = await _taskService.GetListAsync(UserId, search, categoryId, tagId, dueFilter, page, PageSize);

            model.Categories = await _categoryService.GetCategoryOptionsAsync(UserId);
            model.Tags = await _tagService.GetTagOptionsAsync(UserId);

            return View(model);
        }

        private async Task FillOptionsAsync(TaskFormViewModel form)
        {
            form.Categories = await _categoryService.GetCategoryOptionsAsync(UserId);
            form.Tags = await _tagService.GetTagOptionsAsync(UserId);
        }

        private async Task ValidateOwnershipAsync(TaskFormViewModel form)
        {
            if (!await _categoryService.IsUsableAsync(form.CategoryId, UserId))
            {
                ModelState.AddModelError(nameof(form.CategoryId), InvalidCategoryMsg);
            }

            if (!await _tagService.AreUsableAsync(form.SelectedTagIds, form.CategoryId, UserId))
            {
                ModelState.AddModelError(nameof(form.SelectedTagIds), InvalidTagMsg);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            TaskFormViewModel form = new TaskFormViewModel();
            await FillOptionsAsync(form);
            return View(form);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TaskFormViewModel form)
        {
            await ValidateOwnershipAsync(form);

            if (!ModelState.IsValid)
            {
                await FillOptionsAsync(form);
                return View(form);
            }

            await _taskService.CreateAsync(form, UserId);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            TaskFormViewModel? form = await _taskService.GetFormAsync(id, UserId);

            if (form == null)
            {
                return NotFound();
            }

            await FillOptionsAsync(form);
            return View(form);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(TaskFormViewModel form, int id)
        {
            if (form.Id != id)
            {
                return NotFound();
            }

            await ValidateOwnershipAsync(form);

            if (!ModelState.IsValid)
            {
                await FillOptionsAsync(form);
                return View(form);
            }

            bool isUpdated = await _taskService.UpdateAsync(form, UserId);

            if (!isUpdated)
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            TaskFormViewModel? form = await _taskService.GetFormAsync(id, UserId);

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
            bool isDeleted = await _taskService.DeleteAsync(id, UserId);

            if (!isDeleted)
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
