using Microsoft.AspNetCore.Mvc;
using NextUp.Models;
using NextUp.Services.Interfaces;
using static NextUp.Common.ValidationConstants.CommonCategoryConstants;
using static NextUp.Common.ErrorMessages;
using Microsoft.AspNetCore.Authorization;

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
            List<Category> categories = await _service.GetAllAsync(UserId);
            return View(categories);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Category category)
        {
            if (!ModelState.IsValid)
            {
                return View(category);
            }

            if (await _service.IsDuplicateAsync(category, UserId))
            {
                ModelState.AddModelError(nameof(category.Name), DuplicateCategoryMsg);
                return View(category);
            }

            await _service.CreateAsync(category, UserId);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            if (id == GlobalCategoryId) //Global category (id = 1) can't be edited
            {
                return RedirectToAction(nameof(Index));
            }

            Category? category = await _service.GetByIdAsync(id, UserId);

            if (category == null)
            {
                return NotFound();
            }

            return View(category);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Category category)
        {
            if (id != category.Id || id == GlobalCategoryId) //Global category (id = 1) can't be edited
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return View(category);
            }

            if (await _service.IsDuplicateAsync(category, UserId))
            {
                ModelState.AddModelError(nameof(category.Name), DuplicateCategoryMsg);
                return View(category);
            }

            bool isUpdated = await _service.UpdateAsync(category, UserId);

            if (!isUpdated)
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            if (id == GlobalCategoryId) // Global category (id = 1) can't be deleted
            {
                return RedirectToAction(nameof(Index));
            }

            Category? category = await _service.GetByIdAsync(id, UserId);

            if (category == null)
            {
                return NotFound();
            }

            return View(category);
        }

        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            bool isDeleted = await _service.DeleteAsync(id, UserId);

            if (!isDeleted)
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
