
using ShopManagement.Models;

namespace ShopManagement.ViewModels
{
    public class SaleDto
    {
        public int SaleId { get; set; }
        public DateTime Date { get; set; }
        public int? CustomerId { get; set; }
        public string? CustomerName { get; set; }
        public List<SaleItemDto> SaleItems { get; set; } = new List<SaleItemDto>();
        public string? NewCustomerName { get; set; } // Walk-in customer

        public decimal TotalPaid { get; set; }
        public decimal Discount { get; set; }
        public PaymentMethod PaymentMethod { get; set; } = PaymentMethod.Cash;
        public string? CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        // Computed properties
        public decimal TotalAmount => SaleItems.Sum(si => si.LineTotal);
        public decimal Balance => TotalAmount - (TotalPaid + Discount);
    }

}
