using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json;

public class Product
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Product Name is required.")]
    [StringLength(200, MinimumLength = 5)]
    public string Name { get; set; }

    [Required(ErrorMessage = "Description is required.")]
    public string Description { get; set; }

    [Required(ErrorMessage = "Price is required.")]
    [Range(1, 1000000)]
    [Column(TypeName = "money")]
    public int Price { get; set; }


    [Display(Name = "Main Image")]
    public string? ImageUrl { get; set; }
    


    [Required]
    [Display(Name = "Category")]
    public int CategoryId { get; set; }

    [ForeignKey("CategoryId")]
    public Category? Category { get; set; }

    public bool IsFeatured { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime UpdatedAt { get; set; } = DateTime.Now;
}
