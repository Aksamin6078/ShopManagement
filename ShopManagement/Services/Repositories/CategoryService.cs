using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopManagement.Data;
using ShopManagement.DTOs;
using ShopManagement.Models;
using ShopManagement.Services.Interfaces;

namespace ShopManagement.Services.Repositories
{
    public class CategoryService : ICategoryService
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public CategoryService(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public async Task<IEnumerable<CategoryDto>> GetAllCategoriesAsync(string? searchTerm = null)
        {
            var query = _context.Categories.Include(c => c.Products).AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(c =>
                    c.CategoryName.ToLower().Contains(searchTerm) ||
                    c.Products.Any(p => p.ProductName.ToLower().Contains(searchTerm))
                );
            }

            var categories = await query.ToListAsync();

            return categories.Select(c => new CategoryDto
            {
                CategoryId = c.CategoryId,
                CategoryName = c.CategoryName,
                ImageUrl = c.ImageUrl,
                Products = c.Products?.Select(p => new ProductDto
                {
                    ProductId = p.ProductId,
                    ProductName = p.ProductName,
                    CostPrice = p.CostPrice,
                    SellingPrice = p.SellingPrice,
                    Stock = p.Stock,
                    IsAvailable = p.IsAvailable,
                    CategoryId = p.CategoryId,
                    CategoryName = c.CategoryName,
                    ImageUrl = p.ImageUrl
                }).ToList()
            });
        }

        public async Task<CategoryDto?> GetCategoryByIdAsync(int id)
        {
            var category = await _context.Categories
                .Include(c => c.Products).AsNoTracking()
                .FirstOrDefaultAsync(c => c.CategoryId == id);

            if (category == null) return null;

            return new CategoryDto
            {
                CategoryId = category.CategoryId,
                CategoryName = category.CategoryName,
                ImageUrl = category.ImageUrl,
                Products = category.Products?.Select(p => new ProductDto
                {
                    ProductId = p.ProductId,
                    ProductName = p.ProductName,
                    CostPrice = p.CostPrice,
                    SellingPrice = p.SellingPrice,
                    Stock = p.Stock,
                    IsAvailable = p.IsAvailable,
                    CategoryId = p.CategoryId,
                    CategoryName = category.CategoryName,
                    ImageUrl = p.ImageUrl
                }).ToList()
            };
        }

        public async Task<CategoryDto> AddCategoryAsync(CategoryDto categoryDto)
        {
            var category = new Category
            {
                CategoryName = categoryDto.CategoryName
            };

            if (categoryDto.ImageFile != null)
            {
                string folder = Path.Combine(_env.WebRootPath, "uploads/categories");
                if (!Directory.Exists(folder))
                    Directory.CreateDirectory(folder);

                string fileName = Guid.NewGuid() + Path.GetExtension(categoryDto.ImageFile.FileName);
                string filePath = Path.Combine(folder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await categoryDto.ImageFile.CopyToAsync(stream);
                }

                category.ImageUrl = "/uploads/categories/" + fileName;
            }

            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            categoryDto.CategoryId = category.CategoryId;
            categoryDto.ImageUrl = category.ImageUrl;
            return categoryDto;
        }

        public async Task<CategoryDto?> UpdateCategoryAsync(CategoryDto categoryDto)
        {
            var category = await _context.Categories.FindAsync(categoryDto.CategoryId);
            if (category == null) return null;

            category.CategoryName = categoryDto.CategoryName;

            if (categoryDto.ImageFile != null)
            {
                string folder = Path.Combine(_env.WebRootPath, "uploads/categories");
                if (!Directory.Exists(folder))
                    Directory.CreateDirectory(folder);

                string fileName = Guid.NewGuid() + Path.GetExtension(categoryDto.ImageFile.FileName);
                string filePath = Path.Combine(folder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await categoryDto.ImageFile.CopyToAsync(stream);
                }

                category.ImageUrl = "/uploads/categories/" + fileName;
            }

            _context.Categories.Update(category);
            await _context.SaveChangesAsync();

            categoryDto.ImageUrl = category.ImageUrl;
            return categoryDto;
        }

        public async Task<bool> DeleteCategoryAsync(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null) return false;

            if (!string.IsNullOrEmpty(category.ImageUrl))
            {
                string filePath = Path.Combine(_env.WebRootPath, category.ImageUrl.TrimStart('/').Replace("/", "\\"));
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                }
            }

            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<ProductDto>> GetProductsByCategoryAsync(int categoryId)
        {
            var products = await _context.Products
                .Where(p => p.CategoryId == categoryId)
                .ToListAsync();

            return products.Select(p => new ProductDto
            {
                ProductId = p.ProductId,
                ProductName = p.ProductName,
                CostPrice = p.CostPrice,
                SellingPrice = p.SellingPrice,
                Stock = p.Stock,
                IsAvailable = p.IsAvailable,
                CategoryId = p.CategoryId,
                ImageUrl = p.ImageUrl
            });
        }
    }
}
