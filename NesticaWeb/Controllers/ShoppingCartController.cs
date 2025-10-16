using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NesticaWeb.Data;
using NesticaWeb.Models;

namespace NesticaWeb.Controllers
{
    [Authorize]
    public class ShoppingCartController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public ShoppingCartController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        
            _context = context;
        }

        private string GetCartId()
        {
            if (HttpContext.Session.GetString("CartId") == null)
            {
                HttpContext.Session.SetString("CartId", Guid.NewGuid().ToString());
            }
            return HttpContext.Session.GetString("CartId")!;
        }

        public async Task<IActionResult> Index()
        {
            var cartId = GetCartId();
            var items = await _context.ShoppingCartItems
                .Include(i => i.Product)
                .Where(i => i.UserId == cartId)
                .ToListAsync();

            ViewBag.Total = items.Sum(i => i.Product.Price * i.Quantity);
            return View(items);
        }

        public async Task<IActionResult> AddToCart(int productId)
        {
            var cartId = GetCartId();

            var cartItem = await _context.ShoppingCartItems
                .FirstOrDefaultAsync(c => c.ProductId == productId && c.UserId == cartId);

            if (cartItem == null)
            {
                cartItem = new ShoppingCartItem
                {
                    ProductId = productId,
                    UserId = cartId,
                    Quantity = 1
                };
                _context.ShoppingCartItems.Add(cartItem);
            }
            else
            {
                cartItem.Quantity++;
            }

            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> RemoveFromCart(int id)
        {
            var item = await _context.ShoppingCartItems.FindAsync(id);
            if (item != null)
            {
                _context.ShoppingCartItems.Remove(item);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> ClearCart()
        {
            var cartId = GetCartId();
            var items = _context.ShoppingCartItems.Where(i => i.UserId == cartId);

            _context.ShoppingCartItems.RemoveRange(items);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        // ✅ صفحة تأكيد الطلب بعد نجاح الـ Checkout
        public async Task<IActionResult> OrderConfirmation(int id)
        {
            var order = await _context.Orders
                .Include(o => o.OrderDetails)
                .ThenInclude(od => od.Product)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
                return NotFound();

            return View(order);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PlaceOrder(string address, string phone)
        {
            var userId = _userManager.GetUserId(User);
            var cartItems = _context.ShoppingCartItems
                .Include(c => c.Product)
                .Where(c => c.UserId == userId)
                .ToList();

            if (!cartItems.Any())
                return RedirectToAction("Index");

            // إنشاء Order جديد
            var order = new Order
            {
                UserId = userId,
                CreatedAt = DateTime.Now,
                TotalPrice = cartItems.Sum(c => c.Quantity * c.Product.Price),
                ShippingAddress = address,
                PhoneNumber=phone
            };

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            // إضافة تفاصيل الطلب
            foreach (var item in cartItems)
            {
                _context.OrderDetails.Add(new OrderDetails
                {
                    OrderId = order.Id,
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = item.Product.Price
                });
            }

            _context.ShoppingCartItems.RemoveRange(cartItems);
            await _context.SaveChangesAsync();

            return RedirectToAction("OrderConfirmation", new { id = order.Id });
        }

        [HttpGet]
        public IActionResult Checkout()
        {
            return View();
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Checkout")]
        public async Task<IActionResult> Checkoutget()
        {
            var userId = _userManager.GetUserId(User);

            // 1. هات عناصر الكارت
            var cartItems = await _context.ShoppingCartItems
                .Include(c => c.Product)
                .Where(c => c.UserId == userId)
                .ToListAsync();

            if (!cartItems.Any())
            {
                TempData["Error"] = "Your cart is empty!";
                return RedirectToAction("Index", "ShoppingCart");
            }

            // 2. أنشئ Order جديد
            var order = new Order
            {
                UserId = userId,
                CreatedAt = DateTime.Now,
                TotalPrice = cartItems.Sum(c => c.Product.Price * c.Quantity),
                ShippingAddress = "Pending"
            };
            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            // 3. أنشئ OrderDetails لكل منتج
            foreach (var item in cartItems)
            {
                var details = new OrderDetails
                {
                    OrderId = order.Id,
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = item.Product.Price
                };
                _context.OrderDetails.Add(details);
            }

            // 4. امسح الكارت
            _context.ShoppingCartItems.RemoveRange(cartItems);

            // 5. احفظ كل التغييرات
            await _context.SaveChangesAsync();

            TempData["Success"] = "Order placed successfully!";
            return RedirectToAction("MyOrders");
        }

    }
}
