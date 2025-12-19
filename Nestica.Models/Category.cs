using System.ComponentModel.DataAnnotations;

public class Category
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Must Have Name.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Shpuld be between 3-100")]
    [Display(Name = "Category Name")]
    public string Name { get; set; }

    [StringLength(500)]
    public string Description { get; set; }
    public string? ImageUrl { get; set; }

    public ICollection<Product> Products { get; set; } = new List<Product>();
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
}