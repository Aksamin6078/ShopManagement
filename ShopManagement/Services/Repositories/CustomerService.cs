using Microsoft.EntityFrameworkCore;
using ShopManagement.Data;
using ShopManagement.DTOs;
using ShopManagement.Models;
using ShopManagement.Services.Interfaces;

namespace ShopManagement.Services.Repositories
{
    public class CustomerService : ICustomerService
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public CustomerService(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public async Task<IEnumerable<CustomerDto>> GetAllCustomerAsync(string? search = null)
        {
            var query = _context.Customers.AsQueryable();
            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.ToLower();
                query = query.Where(c =>
                    c.CustomerName.ToLower().Contains(search) ||
                    (c.Email != null && c.Email.ToLower().Contains(search)) ||
                    (c.Phone != null && c.Phone.ToLower().Contains(search))||
                    (c.CustomerCode !=null && c.CustomerCode.ToLower().Contains(search))
                );
            }

            var customers = await query
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();

            return customers.Select(MapToDto);
        }

        public async Task<CustomerDto?> GetCustomerByIdAsync(int id)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer == null) return null;
            return MapToDto(customer);
        }

        public async Task<CustomerDto> CreateCustomerAsync(CustomerDto dto)
        {
            string? imageUrl = null;

            if (dto.ImageFile != null)
                imageUrl = await SaveImageAsync(dto.ImageFile);

            string customerCode = await GenerateCustomerCodeAsync();

            var customer = new Customer
            {
                CustomerCode = customerCode,
                CustomerName = dto.CustomerName,
                Phone = dto.Phone,
                Email = dto.Email,
                Address = dto.Address,
                City = dto.City,
                LoyaltyPoints = dto.LoyaltyPoints,
                IsActive = dto.IsActive,
                Notes = dto.Notes,
                ImageUrl = imageUrl,
                CreatedAt = DateTime.UtcNow
            };

            _context.Customers.Add(customer);
            await _context.SaveChangesAsync();

            return MapToDto(customer);
        }

        public async Task<CustomerDto?> UpdateCustomerAsync(CustomerDto dto)
        {
            var customer = await _context.Customers.FindAsync(dto.CustomerId);
            if (customer == null)
                return null;

            if (dto.ImageFile != null)
            {
                if (!string.IsNullOrEmpty(customer.ImageUrl))
                    DeleteImageFile(customer.ImageUrl);

                customer.ImageUrl = await SaveImageAsync(dto.ImageFile);
            }

            // customer.CustomerCode = dto.CustomerCode;

            customer.CustomerName = dto.CustomerName;
            customer.Phone = dto.Phone;
            customer.Email = dto.Email;
            customer.Address = dto.Address;
            customer.City = dto.City;
            customer.LoyaltyPoints = dto.LoyaltyPoints;
            customer.IsActive = dto.IsActive;
            customer.Notes = dto.Notes;
            customer.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return MapToDto(customer);
        }

        public async Task<bool> DeleteCustomerAsync(int id)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer == null)
                return false;

            if (!string.IsNullOrEmpty(customer.ImageUrl))
                DeleteImageFile(customer.ImageUrl);

            _context.Customers.Remove(customer);
            await _context.SaveChangesAsync();
            return true;
        }

        private async Task<string> GenerateCustomerCodeAsync()
        {
            const string prefix = "CUS";
            const int codeLength = 6;

            var lastCustomerCode = await _context.Customers
                .Where(c => !string.IsNullOrEmpty(c.CustomerCode) && c.CustomerCode.StartsWith(prefix))
                .OrderByDescending(c => c.CustomerCode)
                .Select(c => c.CustomerCode)
                .FirstOrDefaultAsync();

            int lastNumber = 0;

            if (!string.IsNullOrEmpty(lastCustomerCode))
            {
                var numericPart = lastCustomerCode.Substring(prefix.Length);
                int.TryParse(numericPart, out lastNumber);
            }

            int nextNumber = lastNumber + 1;
            string customerCode = $"{prefix}{nextNumber.ToString($"D{codeLength}")}";

            return customerCode;
        }

        private async Task<string> SaveImageAsync(IFormFile imageFile)
        {
            var uploadPath = Path.Combine(_env.WebRootPath, "uploads", "customers");
            Directory.CreateDirectory(uploadPath);

            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(imageFile.FileName)}";
            var filePath = Path.Combine(uploadPath, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await imageFile.CopyToAsync(stream);
            }

            return $"/uploads/customers/{fileName}";
        }

        private void DeleteImageFile(string imageUrl)
        {
            var filePath = Path.Combine(_env.WebRootPath, imageUrl.TrimStart('/'));
            if (File.Exists(filePath))
                File.Delete(filePath);
        }

        private static CustomerDto MapToDto(Customer customer) => new CustomerDto
        {
            CustomerId = customer.CustomerId,
            CustomerCode = customer.CustomerCode,
            CustomerName = customer.CustomerName,
            Phone = customer.Phone,
            Email = customer.Email,
            Address = customer.Address,
            City = customer.City,
            LoyaltyPoints = customer.LoyaltyPoints,
            IsActive = customer.IsActive,
            Notes = customer.Notes,
            ImageUrl = customer.ImageUrl,
            CreatedAt = customer.CreatedAt,
            UpdatedAt = customer.UpdatedAt
        };

        public async Task<CustomerDto?> GetCustomerByNameAsync(string name)
        {
            var customer = await _context.Customers
                .FirstOrDefaultAsync(c => c.CustomerName == name);
            if (customer == null) return null;

            return new CustomerDto
            {
                CustomerId = customer.CustomerId,
                CustomerName = customer.CustomerName
            };
        }

    }
}
