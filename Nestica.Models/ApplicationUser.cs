using Microsoft.AspNetCore.Identity;

namespace Nestica.Models
{
    public class ApplicationUser : IdentityUser
    {
        //public string ?FullName { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public string? Adress { get; set; }
    }
}