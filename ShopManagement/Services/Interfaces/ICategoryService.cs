using ShopManagement.DTOs;

namespace ShopManagement.Services.Interfaces
{
    public interface ICategoryService
    {
        Task<IEnumerable<CategoryDto>> GetAllCategoriesAsync(string? searchTerm = null);

        Task<CategoryDto?> GetCategoryByIdAsync(int id);

        Task<CategoryDto> AddCategoryAsync(CategoryDto categoryDto);

        Task<CategoryDto?> UpdateCategoryAsync(CategoryDto categoryDto);

        Task<bool> DeleteCategoryAsync(int id);
        Task<IEnumerable<ProductDto>> GetProductsByCategoryAsync(int categoryId);


    }
}
