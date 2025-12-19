using Nestica.Models.ViewModels;
using System.ComponentModel.DataAnnotations;

namespace Nestica.Models.ViewModels
{
    public class CheckoutViewModel
    {

        [Required(ErrorMessage = "Email address is required")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        [Display(Name = "Email Address")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Phone number is required")]
        [Phone(ErrorMessage = "Invalid phone number")]
        [Display(Name = "Phone Number")]
        public string Phone { get; set; }

        [Required(ErrorMessage = "Address is required")]
        [Display(Name = "Address")]
        public string Address { get; set; }

        [Required(ErrorMessage = "City is required")]
        [Display(Name = "City")]
        public string City { get; set; }

        [Display(Name = "Additional Notes")]
        public string Notes { get; set; }

        [Required(ErrorMessage = "Payment method is required")]
        [Display(Name = "Payment Method")]
        public string PaymentMethod { get; set; }

        public List<CartItemViewModel> CartItems { get; set; } = new List<CartItemViewModel>();
        public decimal CartTotal { get; set; }

        public List<string> PaymentMethods => new List<string>
        {
            "Cash on Delivery",
            "Credit Card",
            "E-Wallet"
        };
        [Required(ErrorMessage = "الاسم مطلوب")]
        public string FullName { get; set; }

      
    }
}