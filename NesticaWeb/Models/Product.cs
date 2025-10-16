using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace NesticaWeb.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Product name is required")]
        [DisplayName("Product Name")]
        [MaxLength(100)]
        public string Name { get; set; }

        [DisplayName("Description")]
        [MaxLength(300)]
        public string? Description { get; set; }

        [Required]
        [Range(0.01, 100000, ErrorMessage = "Price must be greater than zero")]
        [DataType(DataType.Currency)]
        public decimal Price { get; set; }

        [DisplayName("Image URL")]
        [DataType(DataType.ImageUrl)]
        public string? ImageUrl { get; set; }

        [Required]
        [Range(0, 10000, ErrorMessage = "Stock must be non-negative")]
        public int Stock { get; set; }

        // Foreign Key
        [DisplayName("Category")]
        [Required]
        public int CategoryId { get; set; }

        public Category? Category { get; set; }
    }
}
