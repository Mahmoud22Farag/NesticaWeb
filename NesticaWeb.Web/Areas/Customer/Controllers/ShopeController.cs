using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Nestica.Data;
using Nestica.Models;
using Nestica.Models.ViewModels;
using Newtonsoft.Json;

namespace NesticaWeb.Controllers
{
    public class ShopController : Controller
    {
        private readonly ApplicationDbContext _context;
        private const string CartSessionKey = "Cart";

        public ShopController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 🛒 عرض المنتجات في الصفحة الرئيسية للمتجر
        public async Task<IActionResult> Index()
        {
            var products = await _context.Products
                .Include(p => p.Category)
                .Where(p => p.IsActive)
                .ToListAsync();

            return View(products);
        }

        // 🧺 عرض محتويات السلة
        public IActionResult Cart()
        {
            var cart = GetCartItems();
            return View(cart);
        }

        // ➕ إضافة منتج للسلة
        [HttpPost]
        public async Task<IActionResult> AddToCart(int productId, int quantity = 1)
        {
            var product = await _context.Products.FindAsync(productId);
            if (product == null)
                return Json(new { success = false, message = "المنتج غير موجود" });

            var cart = GetCartItems();

            var existingItem = cart.FirstOrDefault(c => c.ProductId == productId);
            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
            }
            else
            {
                cart.Add(new CartItem
                {
                    ProductId = product.Id,
                    Name = product.Name,
                    Price = product.Price,
                    Quantity = quantity,
                    ImageUrl = product.ImageUrl
                });
            }

            SaveCartItems(cart);

            return Json(new { success = true, message = "✅ تم إضافة المنتج إلى السلة" });
        }

        // ❌ إزالة منتج من السلة
        [HttpPost]
        public IActionResult RemoveFromCart(int productId)
        {
            var cart = GetCartItems();
            var item = cart.FirstOrDefault(c => c.ProductId == productId);
            if (item != null)
            {
                cart.Remove(item);
                SaveCartItems(cart);
            }

            return Json(new { success = true, message = "🗑️ تم إزالة المنتج من السلة" });
        }

        // 🔄 تحديث الكمية
        [HttpPost]
        public IActionResult UpdateCartQuantity(int productId, int quantity)
        {
            var cart = GetCartItems();
            var item = cart.FirstOrDefault(c => c.ProductId == productId);
            if (item != null)
            {
                item.Quantity = quantity;
                SaveCartItems(cart);
            }

            return Json(new { success = true, message = "🔁 تم تحديث الكمية" });
        }

        // 💳 صفحة الدفع
        [HttpGet]
        public IActionResult Checkout()
        {
            if (!User.Identity.IsAuthenticated)
            {
                TempData["Error"] = "يجب تسجيل الدخول لإتمام الشراء.";
                return RedirectToAction("Login", "Account");
            }

            var cart = GetCartItems() ?? new List<CartItem>();
            if (!cart.Any())
            {
                TempData["Error"] = "السلة فارغة.";
                return RedirectToAction("Cart");
            }

            var model = new CheckoutViewModel
            {
                //CartItems = cart.),
                CartTotal = cart.Sum(c => c.Price * c.Quantity)
            };

            return View(model);
        }

        // 💾 تنفيذ عملية الشراء
        [HttpPost]
        public async Task<IActionResult> Checkout(CheckoutViewModel model)
        {
            var cart = GetCartItems();
            if (!cart.Any())
            {
                TempData["Error"] = "السلة فارغة.";
                return RedirectToAction("Cart");
            }

            if (ModelState.IsValid)
            {
                var order = new Order
                {
                    UserId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value,
                    TotalAmount = cart.Sum(c => c.Price * c.Quantity),
                    Status = "Pending",
                    OrderDate = DateTime.Now
                };

                _context.Orders.Add(order);
                await _context.SaveChangesAsync();

                // بعد الحفظ نفرّغ السلة
                ClearCart();

                TempData["Success"] = "✅ تم تنفيذ الطلب بنجاح!";
                return RedirectToAction("OrderConfirmation", new { id = order.Id });
            }

            TempData["Error"] = "حدث خطأ أثناء معالجة الطلب.";
            return View(model);
        }

        // ✅ صفحة تأكيد الطلب
        public IActionResult OrderConfirmation(int id)
        {
            ViewBag.OrderId = id;
            return View();
        }

        // 📦 الدوال المساعدة لإدارة السلة
        private List<CartItem> GetCartItems()
        {
            var sessionData = HttpContext.Session.GetString(CartSessionKey);
            if (string.IsNullOrEmpty(sessionData))
                return new List<CartItem>();

            return JsonConvert.DeserializeObject<List<CartItem>>(sessionData);
        }

        private void SaveCartItems(List<CartItem> cart)
        {
            var sessionData = JsonConvert.SerializeObject(cart);
            HttpContext.Session.SetString(CartSessionKey, sessionData);
        }

        private void ClearCart()
        {
            HttpContext.Session.Remove(CartSessionKey);
        }
    }
}
