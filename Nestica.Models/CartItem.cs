using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nestica.Models
{
    public class CartItem
    {
        public int ProductId { get; set; }
        public string Name { get; set; }
        public int Price { get; set; } // نفس النوع اللي في Product
        public int Quantity { get; set; }
        public string? ImageUrl { get; set; }
    }
}
