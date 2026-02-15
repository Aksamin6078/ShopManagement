using ShopManagement.Models;
using System.ComponentModel.DataAnnotations;

namespace ShopManagement.DTOs
{
    public class CustomerDto
    {
        public int CustomerId { get; set; }

        [Display(Name = "Customer Code")]
        [StringLength(50)]
        public string? CustomerCode { get; set; }

        [Required(ErrorMessage = "Customer name is required")]
        [Display(Name = "Customer Name")]
        [StringLength(255)]
        public string CustomerName { get; set; } = string.Empty;

        [Display(Name = "Phone Number")]
        [StringLength(20)]
        [Phone(ErrorMessage = "Invalid phone number format")]
        public string? Phone { get; set; }

        [StringLength(255)]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        public string? Email { get; set; }

        [StringLength(255)]
        public string? Address { get; set; }

        [StringLength(100)]
        public string? City { get; set; }

        [Display(Name = "Loyalty Points")]
        public int LoyaltyPoints { get; set; }

        [Display(Name = "Active Customer")]
        public bool IsActive { get; set; } = true;

        public string? Notes { get; set; }

        [StringLength(500)]
        [Display(Name = "Profile Image URL")]
        public string? ImageUrl { get; set; }

        [Display(Name = "Profile Image")]

        // for image
        public IFormFile? ImageFile { get; set; }  

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        public ICollection<Sale> Sales { get; set; } = new List<Sale>();

    }
}
