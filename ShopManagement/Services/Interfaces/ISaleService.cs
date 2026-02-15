using ShopManagement.ViewModels;

namespace ShopManagement.Services.Interfaces
{
    public interface ISaleService
    {
        Task<IEnumerable<SaleDto>> GetSaleAllAsync(string? customerSearch = null);
        Task<SaleDto?> GetSaleByIdAsync(int id);
        Task<SaleDto> CreateSaleAsync(SaleDto saleDto);
        Task<bool> UpdateSaleAsync(SaleDto saleDto);
        Task<bool> DeleteSaleAsync(int id);

    }
}
