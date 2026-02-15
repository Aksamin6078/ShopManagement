using System.ComponentModel.DataAnnotations;

namespace ShopManagement.DTOs
{
    public class ProductDto
    {
        public int ProductId { get; set; }
        [Display(Name = "Product Name")]
        [Required(ErrorMessage = "Product name is required")]
        [StringLength(255)]
        public string ProductName { get; set; } = string.Empty;
        [Display(Name = "Cost Price")]
        [Required(ErrorMessage = "Cost price is required")]
        [Range(0, double.MaxValue, ErrorMessage = "Cost price must be non-negative")]
        public decimal CostPrice { get; set; } = 0;
        [Display(Name = "Selling Price")]
        [Required(ErrorMessage = "Selling price is required")]
        [Range(0, double.MaxValue, ErrorMessage = "Selling price must be non-negative")]
        public decimal SellingPrice { get; set; } = 0;
        [Display(Name = "Stock")]
        [Required(ErrorMessage = "Stock is required")]
        [Range(0, int.MaxValue, ErrorMessage = "Stock cannot be negative")]
        public int Stock { get; set; } = 0;
        [Display(Name = "Is Available")]
        public bool IsAvailable { get; set; } = true;
        [Display(Name = "Description")]
        [StringLength(1000)]
        public string? Description { get; set; }

        public string? ImageUrl { get; set; }

        //image
        public IFormFile? ImageFile { get; set; }

        [Required(ErrorMessage = "Category is required")]
        public int CategoryId { get; set; }
        [Display(Name = "Category Name")]
        public string? CategoryName { get; set; }

        //categories dropdown 
        public List<CategoryDto>? Categories { get; set; } = new List<CategoryDto>();

    }
}
