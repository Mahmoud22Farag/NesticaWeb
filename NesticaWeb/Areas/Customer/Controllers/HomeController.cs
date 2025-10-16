using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NesticaWeb.Data;
using NesticaWeb.Models;

[Area("Customer")]
public class HomeController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ApplicationDbContext _context;

    public HomeController(UserManager<ApplicationUser> userManager, ApplicationDbContext context)
    {
        _userManager = userManager;
        _context = context;
    }

    // Dashboard: Categories
    public async Task<IActionResult> Index()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
            return RedirectToAction("Login", "Account");

        var categories = await _context.Categories.ToListAsync();

        // Cart count
        var order = await _context.Orders
                    .Include(o => o.OrderDetails)
                    .FirstOrDefaultAsync(o => o.UserId == user.Id && o.CreatedAt.Date == DateTime.Now.Date);

        ViewBag.CartCount = order?.OrderDetails.Sum(oi => oi.Quantity) ?? 0;

        return View(categories);
    }

    // Products
    public async Task<IActionResult> Products(int categoryId)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
            return RedirectToAction("Login", "Account");

        var category = await _context.Categories
                            .Include(c => c.Products)
                            .FirstOrDefaultAsync(c => c.Id == categoryId);

        if (category == null)
            return NotFound();

        // Cart count
        var order = await _context.Orders
                    .Include(o => o.OrderDetails)
                    .FirstOrDefaultAsync(o => o.UserId == user.Id && o.CreatedAt.Date == DateTime.Now.Date);

        ViewBag.CartCount = order?.OrderDetails.Sum(oi => oi.Quantity) ?? 0;

        return View(category);
    }

    // View Cart
    public async Task<IActionResult> Cart()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
            return RedirectToAction("Login", "Account");

        var order = await _context.Orders
                    .Include(o => o.OrderDetails)
                    .ThenInclude(oi => oi.Product)
                    .FirstOrDefaultAsync(o => o.UserId == user.Id && o.CreatedAt.Date == DateTime.Now.Date);

        if (order == null || !order.OrderDetails.Any())
        {
            TempData["Message"] = "Your cart is empty.";
            return RedirectToAction("Index");
        }

        return View(order);
    }

    // Update Quantity
    [HttpPost]
    public async Task<IActionResult> UpdateQuantity(int orderDetailId, int quantity)
    {
        var item = await _context.OrderDetails.FindAsync(orderDetailId);
        if (item != null)
        {
            if (quantity > 0)
            {
                item.Quantity = quantity;
                _context.OrderDetails.Update(item);
            }
            else
            {
                _context.OrderDetails.Remove(item);
            }
            await _context.SaveChangesAsync();
        }
        return RedirectToAction("Cart");
    }

    // Complete Order
    [HttpPost]
    public async Task<IActionResult> CompleteOrder(int orderId)
    {
        var order = await _context.Orders
                    .Include(o => o.OrderDetails)
                    .FirstOrDefaultAsync(o => o.Id == orderId);

        if (order != null)
        {
            // هنا ممكن تعمل منطق اكتمال الطلب، مثلا تغيير حالة الطلب أو ارسال ايميل
            TempData["Message"] = "Your order has been completed!";
            // لحذف الكارت الحالي بعد اكتمال الطلب:
            _context.OrderDetails.RemoveRange(order.OrderDetails);
            _context.Orders.Remove(order);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction("Index");
    }

    // My Orders
    public async Task<IActionResult> Orders()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
            return RedirectToAction("Login", "Account");

        var orders = await _context.Orders
                            .Where(o => o.UserId == user.Id)
                            .Include(o => o.OrderDetails)
                            .ThenInclude(oi => oi.Product)
                            .ToListAsync();

        return View(orders);
    }
}
