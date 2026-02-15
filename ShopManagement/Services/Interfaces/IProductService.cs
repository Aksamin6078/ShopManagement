using ShopManagement.DTOs;

namespace ShopManagement.Services.Interfaces
{
    public interface IProductService
    {
        Task<List<ProductDto>> GetAllProductAsync();
        Task<ProductDto?> GetProductByIdAsync(int productId);
        Task<ProductDto> CreateProductAsync(ProductDto productDto);
        Task<ProductDto?> UpdateProductAsync(ProductDto productDto);
        Task<bool> DeleteProductAsync(int productId);
        Task<List<ProductDto>> SearchProductAsync(string? name = null, int? categoryId = null,
                                           decimal? minPrice = null, decimal? maxPrice = null,
                                           bool? isAvailable = null);

    }
}
