using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShopManagement.Models
{
    [Table("Categorys")]
    public class Category
    {
        [Key]
        public int CategoryId { get; set; }
        [Required]
        [StringLength(255)]
        public string CategoryName { get; set; }= string.Empty;

        [StringLength(500)]
        public string? ImageUrl { get; set; }
        public ICollection<Product>? Products { get; set; } = new List<Product>();
    }
}
