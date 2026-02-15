using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShopManagement.Models
{
    [Table("Returns")]
    public class Return
    {
        [Key]
        public int ReturnId { get; set; }
        public DateTime Date { get; set; } = DateTime.UtcNow;
        public int SaleId { get; set; }
        public Sale Sale { get; set; } = null!;
        public ICollection<ReturnItem> ReturnItems { get; set; } = new List<ReturnItem>();

    }
}
