using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShopManagement.Models
{
    [Table("StockTransactions")]
    public class StockTransaction
    {
        [Key]
        public int TransactionId { get; set; }

        public int ProductId { get; set; }
        public Product Product { get; set; } = null!;

        public DateTime Date { get; set; } = DateTime.UtcNow;

        public int QuantityChange { get; set; } 

        [Column(TypeName = "nvarchar(50)")]
        public StockTransactionType Type { get; set; } = StockTransactionType.Adjustment;

        public int? ReferenceId { get; set; } 
        [StringLength(50)]
        public string? Source { get; set; } 

        [StringLength(255)]
        public string? Remarks { get; set; }

        [StringLength(100)]
        public string? CreatedBy { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

    public enum StockTransactionType
    {
        Purchase,
        Sale,
        ReturnIn,
        ReturnOut,
        Adjustment
    }

}
