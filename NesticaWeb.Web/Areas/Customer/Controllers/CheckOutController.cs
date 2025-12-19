using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Nestica.Data;
using Nestica.Models;
using Nestica.Models.ViewModels;
using Nestica.Services;
namespace Nestica.Controllers
{
    public class CheckoutController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IShoppingCartService _shoppingCartService;
        private readonly UserManager<ApplicationUser> _userManager;

        public CheckoutController(
            ApplicationDbContext context,
            IShoppingCartService shoppingCartService,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _shoppingCartService = shoppingCartService;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var cartItems = _shoppingCartService.GetCartItems();

            if (!cartItems.Any())
            {
                TempData["Error"] = "سلة التسوق فارغة";
                return RedirectToAction("Cart", "Shop");
            }

            var viewModel = new CheckoutViewModel
            {
                CartItems = cartItems,
                CartTotal = _shoppingCartService.GetCartTotal()
            };

            // إذا اليوزر مسجل دخول، نملأ بياناته
            if (User.Identity.IsAuthenticated)
            {
                var user = await _userManager.GetUserAsync(User);
                if (user != null)
                {
                    viewModel.Email = user.Email;
                   // viewModel.FullName = user.FullName;
                    viewModel.Phone = user.PhoneNumber;
                }
            }

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PlaceOrder(CheckoutViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.CartItems = _shoppingCartService.GetCartItems();
                model.CartTotal = _shoppingCartService.GetCartTotal();
                return View("Index", model);
            }

            var cartItems = _shoppingCartService.GetCartItems();

            if (!cartItems.Any())
            {
                TempData["Error"] = "سلة التسوق فارغة";
                return RedirectToAction("Cart", "Shop");
            }

            try
            {
                // إنشاء الطلب
                var order = new Order
                {
                    OrderNumber = GenerateOrderNumber(),
                    UserId = User.Identity.IsAuthenticated ? _userManager.GetUserId(User) : null,
                    //FullName = model.FullName,
                    Email = model.Email,
                    Phone = model.Phone,
                    Address = model.Address,
                    City = model.City,
                    TotalAmount = _shoppingCartService.GetCartTotal(),
                    Status = "معلق",
                    OrderDate = DateTime.Now,
                    PaymentMethod = model.PaymentMethod,
                    Notes = model.Notes
                };

                // إضافة عناصر الطلب
                order.OrderDetails = cartItems.Select(item => new OrderDetail
                {
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = item.Price
                }).ToList();

                _context.Orders.Add(order);
                await _context.SaveChangesAsync();

                // تحديث المخزون
               
                await _context.SaveChangesAsync();

                // تفريغ السلة
                _shoppingCartService.ClearCart();

                TempData["Success"] = "تم تقديم طلبك بنجاح! رقم الطلب: " + order.OrderNumber;
                return RedirectToAction("OrderConfirmation", new { id = order.Id });
            }
            catch (Exception ex)
            {
                TempData["Error"] = "حدث خطأ أثناء معالجة الطلب: " + ex.Message;
                model.CartItems = _shoppingCartService.GetCartItems();
                model.CartTotal = _shoppingCartService.GetCartTotal();
                return View("Index", model);
            }
        }

        [HttpGet]
        public async Task<IActionResult> OrderConfirmation(int id)
        {
            var order = await _context.Orders
                .Include(o => o.OrderDetails)
                .ThenInclude(oi => oi.Product)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        private string GenerateOrderNumber()
        {
            return "ORD-" + DateTime.Now.ToString("yyyyMMdd") + "-" + Guid.NewGuid().ToString().Substring(0, 8).ToUpper();
        }
    }
}