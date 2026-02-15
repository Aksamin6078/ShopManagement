using Microsoft.EntityFrameworkCore;
using ShopManagement.Data;
using ShopManagement.Models;
using ShopManagement.Services.Interfaces;
using ShopManagement.ViewModels;

namespace ShopManagement.Services.Repositories
{
    public class SaleService : ISaleService
    {
        private readonly AppDbContext _context;

        public SaleService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<SaleDto>> GetSaleAllAsync(string? customerSearch = null)
        {
            var query = _context.Sales.Include(c => c.Customer).Include(s => s.SaleItems)
                .ThenInclude(p => p.Product).AsQueryable();

            if (!string.IsNullOrWhiteSpace(customerSearch)) 
            {
                query = query.Where(s =>
                (
                    s.Customer != null && s.Customer.CustomerName.Contains(customerSearch) ||
                    s.Customer != null && s.Customer.CustomerCode.Contains(customerSearch) ||
                    s.Customer != null && s.Customer.Phone.Contains(customerSearch)
                ));
            }

            return await query.Select(s => new SaleDto
            {
                SaleId = s.SaleId,
                Date = s.Date,
                CustomerId = s.CustomerId,
                CustomerName = s.Customer != null ? s.Customer.CustomerName : "",
                TotalPaid = s.TotalPaid,
                Discount = s.Discount,
                CreatedBy = s.CreatedBy,
                CreatedAt = s.CreatedAt,
                SaleItems = s.SaleItems.Select(si => new SaleItemDto
                {
                    SaleItemId = si.SaleItemId,
                    ProductId = si.ProductId,
                    ProductName = si.Product.ProductName,
                    Quantity = si.Quantity,
                    UnitPrice = si.UnitPrice,
                    Discount = si.Discount,
                    CostPrice = si.Product.CostPrice
                }).ToList()
            }).ToListAsync();
        }

        public async Task<SaleDto?> GetSaleByIdAsync(int id)
        {
            return await _context.Sales
                .Include(s => s.SaleItems)
                    .ThenInclude(si => si.Product)
                .Include(s => s.Customer)
                .Select(s => new SaleDto
                {
                    SaleId = s.SaleId,
                    Date = s.Date,
                    CustomerId = s.CustomerId,
                    CustomerName = s.Customer != null ? s.Customer.CustomerName : "",
                    TotalPaid = s.TotalPaid,
                    Discount = s.Discount,
                    CreatedBy = s.CreatedBy,
                    CreatedAt = s.CreatedAt,
                    SaleItems = s.SaleItems.Select(si => new SaleItemDto
                    {
                        ProductId = si.ProductId,
                        ProductName = si.Product.ProductName,
                        Quantity = si.Quantity,
                        UnitPrice = si.UnitPrice,
                        Discount = si.Discount,
                        CostPrice = si.Product.CostPrice
                    }).ToList()
                }).FirstOrDefaultAsync(s => s.SaleId == id);
        }



        public async Task<SaleDto> CreateSaleAsync(SaleDto saleDto)
        {
            var sale = new Sale
            {
                Date = saleDto.Date,
                CustomerId = saleDto.CustomerId!,
                TotalPaid = saleDto.TotalPaid,
                Discount = saleDto.Discount,
                PaymentMethod = saleDto.PaymentMethod,
                CreatedBy = saleDto.CreatedBy,
                CreatedAt = DateTime.UtcNow,
                SaleItems = new List<SaleItem>()
            };

            foreach (var si in saleDto.SaleItems)
            {
                var product = await _context.Products.FindAsync(si.ProductId);
                if (product == null)
                    throw new Exception($"Product with ID {si.ProductId} not found.");

                if (product.Stock < si.Quantity)
                    throw new Exception($"Not enough stock for {product.ProductName}.");

                product.Stock -= si.Quantity;

                sale.SaleItems.Add(new SaleItem
                {
                    ProductId = si.ProductId,
                    Quantity = si.Quantity,
                    UnitPrice = si.UnitPrice,
                    Discount = si.Discount
                });
            }

            _context.Sales.Add(sale);
            await _context.SaveChangesAsync();

            saleDto.SaleId = sale.SaleId;
            return saleDto;
        }



        public async Task<bool> UpdateSaleAsync(SaleDto saleDto)
        {
            var sale = await _context.Sales.Include(s => s.SaleItems)
                .FirstOrDefaultAsync(s => s.SaleId == saleDto.SaleId);

            if (sale == null) return false;

            sale.CustomerId = saleDto.CustomerId;
            sale.TotalPaid = saleDto.TotalPaid;
            sale.Discount = saleDto.Discount;
            sale.PaymentMethod = saleDto.PaymentMethod;
            sale.UpdatedAt = DateTime.UtcNow;

            _context.SaleItems.RemoveRange(sale.SaleItems);
            sale.SaleItems = saleDto.SaleItems.Select(si => new SaleItem
            {
                ProductId = si.ProductId,
                Quantity = si.Quantity,
                UnitPrice = si.UnitPrice,
                Discount = si.Discount
            }).ToList();

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteSaleAsync(int id)
        {
            var sale = await _context.Sales
                .Include(s => s.SaleItems)
                .ThenInclude(si => si.Product)
                .FirstOrDefaultAsync(s => s.SaleId == id);

            if (sale == null) return false;

            foreach (var item in sale.SaleItems)
            {
                item.Product.Stock += item.Quantity;
            }

            _context.Sales.Remove(sale);
            await _context.SaveChangesAsync();
            return true;
        }


    }
}
