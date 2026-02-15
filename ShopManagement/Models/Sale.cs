using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShopManagement.Models
{
    [Table("Sales")]
    public class Sale
    {
        [Key]
        public int SaleId { get; set; }

        public DateTime Date { get; set; } = DateTime.UtcNow;

        public int? CustomerId { get; set; }
        public Customer? Customer { get; set; }

        public ICollection<SaleItem> SaleItems { get; set; } = new List<SaleItem>();

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalPaid { get; set; } = decimal.Zero;

        [Column(TypeName = "decimal(18,2)")]
        public decimal Discount { get; set; } = decimal.Zero;

        [NotMapped]
        public decimal TotalAmount => SaleItems.Sum(i => i.Quantity * i.UnitPrice);

        [NotMapped]
        public decimal Balance => TotalAmount - (TotalPaid + Discount);

        [Column(TypeName = "nvarchar(50)")]
        public PaymentMethod PaymentMethod { get; set; } = PaymentMethod.Cash;

        public string? CreatedBy { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

    }
    
    public enum PaymentMethod
    {
        Cash,
        Card,
        MobilePayment,
        Other
    }

}
