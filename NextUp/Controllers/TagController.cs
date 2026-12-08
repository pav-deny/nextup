using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using NextUp.Models;
using NextUp.Services.Interfaces;
using NextUp.ViewModels.Tag;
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
            TagListViewModel model = await _tagService.GetListAsync(UserId);            
            return View(model);
        }

        private async Task FillOptionsAsync(TagFormViewModel form)
        {
            form.Categories = await _categoryService.GetCategoryOptionsAsync(UserId);
        }

        private async Task ValidateOwnership(TagFormViewModel form)
        {
            if (!await _categoryService.IsUsableAsync(form.CategoryId, UserId))
            {
                ModelState.AddModelError(nameof(form.CategoryId), InvalidCategoryMsg);
            }

            if (!string.IsNullOrWhiteSpace(form.Name))
            {
                int? excludeId = form.Id == 0 ? null : form.Id;

                if (await _tagService.IsDuplicateAsync(form.Name.Trim(), form.CategoryId, UserId, excludeId))
                {
                    ModelState.AddModelError(nameof(form.Name), DuplicateTagMsg);
                }
            }
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            TagFormViewModel form = new TagFormViewModel();
            await FillOptionsAsync(form);
            return View(form);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TagFormViewModel form)
        {
            await ValidateOwnership(form);

            if (!ModelState.IsValid)
            {
                await FillOptionsAsync(form);
                return View(form);
            }

            if (await _tagService.IsDuplicateAsync(form.Name, form.CategoryId, UserId, null))
            {
                ModelState.AddModelError(nameof(form.Name), DuplicateTagMsg);
            }

            await _tagService.CreateAsync(form, UserId);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            TagFormViewModel? form = await _tagService.GetFormAsync(id, UserId);

            if (form == null)
            {
                return NotFound();
            }

            await FillOptionsAsync(form);
            return View(form);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, TagFormViewModel form)
        {
            if (form.Id != id)
            {
                return NotFound();
            }

            await ValidateOwnership(form);

            if (!ModelState.IsValid)
            {
                await FillOptionsAsync(form);
                return View(form);
            }

            if (await _tagService.IsDuplicateAsync(form.Name, form.CategoryId, UserId, form.Id))
            {
                ModelState.AddModelError(nameof(form.Name), DuplicateTagMsg);
            }

            bool isUpdated = await _tagService.UpdateAsync(form, UserId);

            if (!isUpdated)
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            TagFormViewModel? form = await _tagService.GetFormAsync(id, UserId);

            if (form == null)
            {
                return NotFound();
            }

            return View(form);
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