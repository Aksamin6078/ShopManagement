using Microsoft.AspNetCore.Mvc;
using ShopManagement.DTOs;
using ShopManagement.Services.Interfaces;

namespace ShopManagement.Controllers
{
    public class CategoriesController : Controller
    {
        private readonly ICategoryService _categoryService;

        public CategoriesController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        [HttpGet]
        [ResponseCache(Duration = 60, Location = ResponseCacheLocation.Client)]

        public async Task<IActionResult> Index(string? searchTerm)
        {
            var categories = await _categoryService.GetAllCategoriesAsync(searchTerm);
            ViewBag.SearchTerm = searchTerm;
            return View(categories);
        }

        public async Task<IActionResult> Details(int id)
        {
            var category = await _categoryService.GetCategoryByIdAsync(id);
            if (category == null)
            {
                return NotFound();
            }
            return View(category);

        }

        [HttpGet]
        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CategoryDto categoryDto)
        {
            if (!ModelState.IsValid)
            {
                return View(categoryDto);
            }

            var createdCategory = await _categoryService.AddCategoryAsync(categoryDto);
            return RedirectToAction(nameof(Index));

        }


        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var category = await _categoryService.GetCategoryByIdAsync(id);
            if (category == null) return NotFound();

            return View(category);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CategoryDto categoryDto)
        {
            if (id != categoryDto.CategoryId) return BadRequest();

            if (!ModelState.IsValid) return View(categoryDto);

            var updatedCategory = await _categoryService.UpdateCategoryAsync(categoryDto);
            if (updatedCategory == null) return NotFound();

            return RedirectToAction(nameof(Index));

        }

        public async Task<IActionResult> Delete(int id)
        {
            var category = await _categoryService.GetCategoryByIdAsync(id);
            if (category == null) return NotFound();

            await _categoryService.DeleteCategoryAsync(id);

            return RedirectToAction(nameof(Index));
        }

    }
}
