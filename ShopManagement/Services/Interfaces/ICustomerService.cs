using ShopManagement.DTOs;

namespace ShopManagement.Services.Interfaces
{
    public interface ICustomerService
    {
        Task<IEnumerable<CustomerDto>> GetAllCustomerAsync(string? search = null);
        Task<CustomerDto?> GetCustomerByNameAsync(string name);
        Task<CustomerDto?> GetCustomerByIdAsync(int id);
        Task<CustomerDto> CreateCustomerAsync(CustomerDto dto);
        Task<CustomerDto?> UpdateCustomerAsync(CustomerDto dto);
        Task<bool> DeleteCustomerAsync(int id);
    }
}
