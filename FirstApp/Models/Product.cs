using System.ComponentModel.DataAnnotations;

namespace FirstApp.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required, StringLength(40)]
        public string Name { get; set; } = string.Empty;

        [Range(0, 10000)]
        public decimal Price { get; set; }

        [StringLength(40)]
        public string? Category { get; set; }
    }
}
