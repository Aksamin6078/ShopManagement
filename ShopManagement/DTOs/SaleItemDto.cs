using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using ShopManagement.Models;

namespace ShopManagement.ViewModels
{
    public class SaleItemDto
    {
        public int SaleItemId { get; set; }

        [Required]
        [Display(Name = "Product")]
        public int ProductId { get; set; }

        [Display(Name = "Product Name")]
        public string ProductName { get; set; } = string.Empty;

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be greater than 0.")]
        public int Quantity { get; set; }

        [Required]
        [DataType(DataType.Currency)]
        [Display(Name = "Unit Price")]
        public decimal UnitPrice { get; set; }

        [DataType(DataType.Currency)]
        public decimal Discount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal CostPrice { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Computed properties
        public decimal LineTotal => Math.Round((UnitPrice * Quantity) - Discount, 2);
        public decimal Profit => Math.Round(LineTotal - (CostPrice * Quantity), 2);

        public ICollection<Product> Products { get; set; }= new List<Product>();

    }


}
