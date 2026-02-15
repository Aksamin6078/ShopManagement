using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShopManagement.Models
{
    [Table("ProfitRecords")]
    public class ProfitRecord
    {
        [Key]
        public int ProfitRecordId { get; set; }
        public int Year { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalRevenue { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalCost { get; set; }

        [NotMapped]
        public decimal Profit => TotalRevenue - TotalCost;

        [NotMapped]
        public decimal ProfitMargin => TotalRevenue == 0 ? 0 : (Profit / TotalRevenue) * 100;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

    }
}
