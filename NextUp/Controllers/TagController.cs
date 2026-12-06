using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using NextUp.Models;
using NextUp.Services.Interfaces;
using static NextUp.Common.ErrorMessages;

namespace NextUp.Controllers
{
    [Authorize]
    public class TagController : BaseController
    {
        private readonly ITagService _tagService;
        private readonly ICategoryService _categoryService;

        public TagController(ITagService tagService, ICategoryService categoryService)
        {
            _tagService = tagService;
            _categoryService = categoryService;
        }

        public async Task<IActionResult> Index()
        {
            await LoadCategoriesAsync();
            List<Tag> tags = await _tagService.GetAllAsync(UserId);
            return View(tags);
        }

        //Helper method - loads categories; used to load the categories where they are used, like in the Create and Edit category `selection
        private async Task LoadCategoriesAsync()
        {
            List<Category> categories = await _categoryService.GetAllAsync(UserId);
            ViewBag.Categories = new SelectList(categories, "Id", "Name");
        }


        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadCategoriesAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Tag tag)
        {
            if (!ModelState.IsValid)
            {
                await LoadCategoriesAsync();
                return View(tag);
            }

            if (await _tagService.IsDuplicateAsync(tag, UserId))
            {
                await LoadCategoriesAsync();
                ModelState.AddModelError(nameof(tag.Name), DuplicateTagMsg);
                return View(tag);
            }

            if (!await _categoryService.IsUsableAsync(tag.CategoryId, UserId))
            {
                ModelState.AddModelError(nameof(tag.CategoryId), InvalidCategoryMsg);
                await LoadCategoriesAsync();
                return View(tag);
            }

            await _tagService.CreateAsync(tag, UserId);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            Tag? tag = await _tagService.GetByIdAsync(id, UserId);

            if (tag == null)
            {
                return NotFound();
            }

            await LoadCategoriesAsync();

            return View(tag);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Tag tag)
        {
            if (tag.Id != id)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                await LoadCategoriesAsync();
                return View(tag);
            }

            if (await _tagService.IsDuplicateAsync(tag, UserId))
            {
                await LoadCategoriesAsync();
                ModelState.AddModelError(nameof(tag.Name), DuplicateTagMsg);
                return View(tag);
            }

            if (!await _categoryService.IsUsableAsync(tag.CategoryId, UserId))
            {
                ModelState.AddModelError(nameof(tag.CategoryId), InvalidCategoryMsg);
                await LoadCategoriesAsync();
                return View(tag);
            }

            bool isUpdated = await _tagService.UpdateAsync(tag, UserId);

            if (!isUpdated)
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            Tag? tag = await _tagService.GetByIdAsync(id, UserId);

            if (tag == null)
            {
                return NotFound();
            }

            return View(tag);
        }

        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            bool isDeleted = await _tagService.DeleteAsync(id, UserId);

            if (!isDeleted)
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}