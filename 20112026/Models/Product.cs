using System.ComponentModel.DataAnnotations;

namespace _20112026.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [StringLength(100)]
        public string Name { get; set; }
        [Range(0.01, 10000.00)]
        public decimal Price { get; set; }

        public string? Description { get; set; }

    }
}
