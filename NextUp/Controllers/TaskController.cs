using Azure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using NextUp.Models;
using NextUp.Services.Interfaces;
using static NextUp.Common.ErrorMessages;

namespace NextUp.Controllers
{
    [Authorize]
    public class TaskController : BaseController
    {
        private readonly ITaskService _taskService;
        private readonly ICategoryService _categoryService;
        private readonly ITagService _tagService;

        public TaskController(ITaskService taskService, ICategoryService categoryService, ITagService tagService)
        {
            _taskService = taskService;
            _categoryService = categoryService;
            _tagService = tagService;
        }

        public async Task<IActionResult> Index()
        {
            List<TaskItem> tasks = await _taskService.GetAllAsync(UserId);
            return View(tasks);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadFormDataAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TaskItem task, List<int>? tagIds)
        {
            if (!ModelState.IsValid)
            {
                await LoadFormDataAsync();
                return View(task);
            }

            if (!await _categoryService.IsUsableAsync(task.CategoryId, UserId))
            {
                ModelState.AddModelError(nameof(task.CategoryId), InvalidCategoryMsg);
                await LoadFormDataAsync();
                return View(task);
            }

            await _taskService.CreateAsync(task, tagIds, UserId);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            TaskItem? task = await _taskService.GetByIdAsync(id, UserId);

            if (task == null)
            {
                return NotFound();
            }

            List<int> selectedIds = task.TaskTags.Select(tt => tt.TagId).ToList();

            await LoadFormDataAsync(selectedIds);
            return View(task);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(TaskItem task, int id, List<int>? tagIds)
        {
            if (task.Id != id)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                await LoadFormDataAsync();
                return View(task);
            }

            if (!await _categoryService.IsUsableAsync(task.CategoryId, UserId))
            {
                ModelState.AddModelError(nameof(task.CategoryId), InvalidCategoryMsg);
                await LoadFormDataAsync();
                return View(task);
            }

            bool isUpdated = await _taskService.UpdateAsync(task, tagIds, UserId);

            if (!isUpdated)
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            TaskItem? task = await _taskService.GetByIdAsync(id, UserId);

            if (task == null)
            {
                return NotFound();
            }

            return View(task);
        }

        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            bool isDeleted = await _taskService.DeleteAsync(id, UserId);

            if (!isDeleted)
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Index));
        }

        //Loads the Tags and the Categories; Used in places like the Category selection and the Tag selection
        private async Task LoadFormDataAsync(List<int>? selectedTagIds = null)
        {
            List<Category> categories = await _categoryService.GetAllAsync(UserId);
            ViewBag.Categories = new SelectList(categories, "Id", "Name");

            List<Tag> tags = await _tagService.GetAllAsync(UserId);
            ViewBag.TagList = tags;
            ViewBag.SelectedTagIds = selectedTagIds ?? new List<int>(); //Shows which tags are selected (Used in Edit)
            //If there are none, it creates an empty list
        }
    }
}
