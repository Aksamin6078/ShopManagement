using Microsoft.EntityFrameworkCore;
using ShopManagement.Data;
using ShopManagement.DTOs;
using ShopManagement.Models;
using ShopManagement.Services.Interfaces;

namespace ShopManagement.Services
{
    public class ProductService : IProductService
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public ProductService(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public async Task<List<ProductDto>> GetAllProductAsync()
        {
            return await _context.Products
                .Include(p => p.Category)
                .Select(p => MapToDto(p))
                .ToListAsync();
        }

        public async Task<ProductDto?> GetProductByIdAsync(int productId)
        {
            var product = await _context.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.ProductId == productId);

            return product == null ? null : MapToDto(product);
        }

        public async Task<ProductDto> CreateProductAsync(ProductDto productDto)
        {
            string? imageUrl = null;

            if (productDto.ImageFile != null)
                imageUrl = await SaveImageAsync(productDto.ImageFile);

            var product = new Product
            {
                ProductName = productDto.ProductName,
                CostPrice = productDto.CostPrice,
                SellingPrice = productDto.SellingPrice,
                Stock = productDto.Stock,
                IsAvailable = productDto.IsAvailable,
                Description = productDto.Description,
                ImageUrl = imageUrl,
                CategoryId = productDto.CategoryId
            };

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            return MapToDto(product);
        }

        public async Task<ProductDto?> UpdateProductAsync(ProductDto productDto)
        {
            var product = await _context.Products.FindAsync(productDto.ProductId);
            if (product == null) return null;

            if (productDto.ImageFile != null)
            {
                if (!string.IsNullOrEmpty(product.ImageUrl))
                {
                    var oldPath = Path.Combine(_env.WebRootPath, product.ImageUrl.TrimStart('/'));
                    if (File.Exists(oldPath)) File.Delete(oldPath);
                }
                product.ImageUrl = await SaveImageAsync(productDto.ImageFile);
            }

            product.ProductName = productDto.ProductName;
            product.CostPrice = productDto.CostPrice;
            product.SellingPrice = productDto.SellingPrice;
            product.Stock = productDto.Stock;
            product.IsAvailable = productDto.IsAvailable;
            product.Description = productDto.Description;
            product.CategoryId = productDto.CategoryId;

            await _context.SaveChangesAsync();
            return MapToDto(product);
        }

        public async Task<bool> DeleteProductAsync(int productId)
        {
            var product = await _context.Products.FindAsync(productId);
            if (product == null) return false;

            if (!string.IsNullOrEmpty(product.ImageUrl))
            {
                var path = Path.Combine(_env.WebRootPath, product.ImageUrl.TrimStart('/'));
                if (File.Exists(path)) File.Delete(path);
            }

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<ProductDto>> SearchProductAsync(string? name = null,int? categoryId = null,decimal? minPrice = null,decimal? maxPrice = null,bool? isAvailable = null)
        {
            var query = _context.Products.Include(p => p.Category).AsQueryable();

            if (!string.IsNullOrWhiteSpace(name))
                query = query.Where(p => p.ProductName.Contains(name));

            if (categoryId.HasValue)
                query = query.Where(p => p.CategoryId == categoryId.Value);

            if (minPrice.HasValue)
                query = query.Where(p => p.SellingPrice >= minPrice.Value);

            if (maxPrice.HasValue)
                query = query.Where(p => p.SellingPrice <= maxPrice.Value);

            if (isAvailable.HasValue)
                query = query.Where(p => p.IsAvailable == isAvailable.Value);

            return await query.Select(p => MapToDto(p)).ToListAsync();
        }

        private async Task<string> SaveImageAsync(IFormFile imageFile)
        {
            var folder = Path.Combine(_env.WebRootPath, "uploads", "products");
            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(imageFile.FileName)}";
            var filePath = Path.Combine(folder, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await imageFile.CopyToAsync(stream);
            }

            return $"/uploads/products/{fileName}";
        }

        private static ProductDto MapToDto(Product product)
        {
            return new ProductDto
            {
                ProductId = product.ProductId,
                ProductName = product.ProductName,
                CostPrice = product.CostPrice,
                SellingPrice = product.SellingPrice,
                Stock = product.Stock,
                IsAvailable = product.IsAvailable,
                Description = product.Description,
                ImageUrl = product.ImageUrl,
                CategoryId = product.CategoryId,
                CategoryName = product.Category?.CategoryName
            };
        }
    }
}
