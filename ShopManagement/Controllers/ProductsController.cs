using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ShopManagement.DTOs;
using ShopManagement.Services.Interfaces;

namespace ShopManagement.Controllers
{
    public class ProductsController : Controller
    {
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;
        public ProductsController(IProductService productService, ICategoryService categoryService)
        {
            _productService = productService;
            _categoryService = categoryService;
        }

        public async Task<IActionResult> Index(string? searchName, int? categoryId)
        {
            var products = await _productService.SearchProductAsync(
                name: searchName,
                categoryId: categoryId
            );

            ViewBag.Categories = await GetCategoriesSelectListAsync();
            ViewBag.SearchName = searchName;
            ViewBag.CategoryId = categoryId;

            return View(products);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var product = await _productService.GetProductByIdAsync(id);
            if (product == null) return NotFound();

            return View(product);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewBag.Categories = await GetCategoriesSelectListAsync();
            return View(new ProductDto());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProductDto productDto)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Categories = await GetCategoriesSelectListAsync();
                return View(productDto);
            }

            await _productService.CreateProductAsync(productDto);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var product = await _productService.GetProductByIdAsync(id);
            if (product == null) return NotFound();

            ViewBag.Categories = await GetCategoriesSelectListAsync();
            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ProductDto productDto)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Categories = await GetCategoriesSelectListAsync();
                return View(productDto);
            }

            var updated = await _productService.UpdateProductAsync(productDto);
            if (updated == null) return NotFound();

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var product= await _productService.DeleteProductAsync(id);
            if (!product)
            {
                return NotFound();
            }
            return RedirectToAction(nameof(Index));
        }



        private async Task<SelectList> GetCategoriesSelectListAsync(int? selectedCategoryId = null)
        {
            var allCategories = await _categoryService.GetAllCategoriesAsync();

            return new SelectList(allCategories, "CategoryId", "CategoryName", selectedCategoryId);
        }



    }
}
