using Nestica.Models;
using System.ComponentModel.DataAnnotations;

namespace Nestica.Models
{
    public class Order
    {
        public int Id { get; set; }

        [Required]
        public string OrderNumber { get; set; }

        public string UserId { get; set; } // للأشخاص المسجلين

        // معلومات العميل
        [Required]
       // public string FullName { get; set; }

       
        [EmailAddress]
       
        public string Email { get; set; }

        [Required]
        public string Phone { get; set; }

        [Required]
        public string Address { get; set; }

        [Required]
        public string City { get; set; }

        public string Notes { get; set; }

        // معلومات الطلب
        public decimal TotalAmount { get; set; }

        public string Status { get; set; } // معلق، مؤكد، شحن، مكتمل، ملغي

        public string PaymentMethod { get; set; }

        public DateTime OrderDate { get; set; } = DateTime.Now;

        public DateTime? ShippedDate { get; set; }

        public DateTime? DeliveredDate { get; set; }

        // Navigation Properties
        public ApplicationUser User { get; set; }
        public ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
    }
}