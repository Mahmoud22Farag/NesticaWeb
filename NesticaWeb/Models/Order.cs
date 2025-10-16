using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace NesticaWeb.Models
{
    public class Order
    {
        public int Id { get; set; }

        [Required]
        [DisplayName("User")]
        public string UserId { get; set; }

        public ApplicationUser? User { get; set; }

        [DisplayName("Order Date")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [DisplayName("Total Price")]
        [DataType(DataType.Currency)]
        public decimal TotalPrice { get; set; }

        [DisplayName("Shipping Address")]
        [MaxLength(200)]
        public string? ShippingAddress { get; set; }

        public ICollection<OrderDetails>? OrderDetails { get; set; }
        [Required]
        [Phone]
        [Display(Name = "Phone Number")]
        public string PhoneNumber { get; set; }
    }
}
