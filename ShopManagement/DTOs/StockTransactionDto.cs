using System;
using System.ComponentModel.DataAnnotations;

namespace ShopManagement.ViewModels
{
    public class StockTransactionDto
    {
        public int TransactionId { get; set; }

        [Display(Name = "Product")]
        public string? ProductName { get; set; }

        [Display(Name = "Quantity Change")]
        public int QuantityChange { get; set; }

        [Display(Name = "Type")]
        public string Type { get; set; } = string.Empty;

        [Display(Name = "Date")]
        public DateTime Date { get; set; }

        [Display(Name = "Reference ID")]
        public int? ReferenceId { get; set; }

        public string? Source { get; set; }
        public string? Remarks { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class CreateStockTransactionDto
    {
        [Required]
        [Display(Name = "Product")]
        public int ProductId { get; set; }

        [Required]
        [Display(Name = "Quantity Change")]
        [Range(-99999, 99999)]
        public int QuantityChange { get; set; }

        [Required]
        [Display(Name = "Type")]
        public string Type { get; set; } = "Adjustment";

        public int? ReferenceId { get; set; }

        [Display(Name = "Source")]
        public string? Source { get; set; }

        [Display(Name = "Remarks")]
        public string? Remarks { get; set; }

        [Display(Name = "Created By")]
        public string? CreatedBy { get; set; }
    }



}
