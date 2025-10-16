using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace NesticaWeb.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Category name is required")]
        [DisplayName("Category Name")]
        [MaxLength(50)]
        public string Name { get; set; }

        [DisplayName("Description")]
        [MaxLength(200)]
        public string? Description { get; set; }
        [DataType(DataType.ImageUrl)]
        public string? ImageUrl { get; set; }

        // Navigation Property
        public ICollection<Product>? Products { get; set; }
    }
}
