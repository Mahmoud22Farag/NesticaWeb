using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Nestica.Data;
using Nestica.Models;

[Area("Admin")]
//[Authorize(Roles = "Admin")]
[Authorize]
public class DashboardController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public DashboardController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        ViewBag.TotalUsers = _userManager.Users.Count();
        ViewBag.TotalProducts = _context.Products.Count();
        ViewBag.TotalCategories = _context.Categories.Count();
        ViewBag.TotalOrders = _context.Orders.Count();
        ViewBag.TotalSales = _context.Orders.Sum(o => o.TotalAmount);

        // ✅ هنسحب البيانات الأول، وبعدين نعمل formatting في الذاكرة (client-side)
        var monthlySales = await _context.Orders
            .GroupBy(o => new { o.OrderDate.Year, o.OrderDate.Month })
            .Select(g => new
            {
                g.Key.Year,
                g.Key.Month,
                Total = g.Sum(o => o.TotalAmount)
            })
            .OrderBy(g => g.Year)
            .ThenBy(g => g.Month)
            .ToListAsync();

        // ✅ بعد ما اتحولت لقائمة، نعمل الـ string format هنا
        var formattedSales = monthlySales.Select(g => new
        {
            Month = $"{g.Month}/{g.Year}",
            Total = g.Total
        }).ToList();

        ViewBag.MonthlySales = formattedSales;

        return View();
    }
}
