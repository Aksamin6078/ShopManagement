using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShopManagement.Models
{
    [Table("SaleItems")]
    public class SaleItem
    {
        [Key]
        public int SaleItemId { get; set; }
        public int SaleId { get; set; }
        public Sale Sale { get; set; } = null!;
        public int ProductId { get; set; }
        public Product Product { get; set; } = null!;
        public int Quantity { get; set; } = 0;

        [Column(TypeName = "decimal(18,2)")]
        public decimal UnitPrice { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Discount { get; set; } = decimal.Zero;

        [NotMapped]
        public decimal LineTotal => (Quantity * UnitPrice) - Discount;

        [Column(TypeName = "decimal(18,2)")]
        public decimal CostPrice { get; set; }

        [NotMapped]
        public decimal Profit => (UnitPrice - CostPrice) * Quantity;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    }

}