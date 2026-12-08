using Microsoft.AspNetCore.Mvc;
using NextUp.Models;
using NextUp.Services.Interfaces;
using static NextUp.Common.ValidationConstants.CommonCategoryConstants;
using static NextUp.Common.ErrorMessages;
using Microsoft.AspNetCore.Authorization;
using NextUp.ViewModels.Category;
using NextUp.Common;

namespace NextUp.Controllers
{
    [Authorize]
    public class CategoryController : BaseController
    {
        private readonly ICategoryService _service;

        public CategoryController(ICategoryService service)
        {
            _service = service;
        }

        public async Task<IActionResult> Index()
        {
            CategoryListViewModel model = await _service.GetListAsync(UserId);
            return View(model);
        }

        private async Task ValidateDuplicateAsync(CategoryFormViewModel form)
        {
            if (string.IsNullOrWhiteSpace(form.Name))
            {
                return;
            }

            int? excludedId = form.Id == 0 ? null : form.Id;

            if (await _service.IsDuplicateAsync(form.Name.Trim(), UserId, excludedId))
            {
                ModelState.AddModelError(nameof(form.Name), DuplicateCategoryMsg);
            }
        }

        [HttpGet]
        public IActionResult Create()
        {
            CategoryFormViewModel form = new CategoryFormViewModel { Color = "#fa7825" };
            return View(form);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CategoryFormViewModel form)
        {
            await ValidateDuplicateAsync(form);

            if (!ModelState.IsValid)
            {
                return View(form);
            }

            await _service.CreateAsync(form, UserId);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            CategoryFormViewModel? form = await _service.GetFormAsync(id, UserId);

            if (form == null)
            {
                return NotFound();
            }

            return View(form);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CategoryFormViewModel form)
        {
            if (id != form.Id)
            {
                return NotFound();
            }

            await ValidateDuplicateAsync(form);

            if (!ModelState.IsValid)
            {
                return View(form);
            }

            bool isUpdated = await _service.UpdateAsync(form, UserId);

            if (!isUpdated)
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            CategoryDeleteViewModel? model = await _service.GetDeleteAsync(id, UserId);

            if (model == null)
            {
                return NotFound();
            }

            return View(model);
        }

        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            DeleteResult result = await _service.DeleteAsync(id, UserId);

            if (result == DeleteResult.NotFound)
            {
                return NotFound();
            }

            if (result == DeleteResult.Protected)
            {
                TempData["Error"] = "The Global category can't be deleted";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
