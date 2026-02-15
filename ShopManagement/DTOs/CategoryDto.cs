using ShopManagement.Models;
using System.ComponentModel.DataAnnotations;

namespace ShopManagement.DTOs
{
    public class CategoryDto
    {
        public int CategoryId { get; set; }
        [Display(Name = "Category Name")]
        [Required]
        [StringLength(255)]
        public string CategoryName { get; set; } = string.Empty;
        [Display(Name = "Image")]
        [StringLength(500)]
        public string? ImageUrl { get; set; }

        public IFormFile? ImageFile { get; set; }


        public ICollection<ProductDto>? Products { get; set; } = new List<ProductDto>();



    }
}
