using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ModernShop.Data;
using ModernShop.ViewModels;

namespace ModernShop.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly AppDbContext _db;

    public AdminController(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var model = new DashboardViewModel
        {
            ProductCount = await _db.Products.CountAsync(),
            CategoryCount = await _db.Categories.CountAsync(),
            OrderCount = await _db.Orders.CountAsync(),
            CustomerCount = await _db.Users.CountAsync(),
            Revenue = await _db.Orders.SumAsync(o => (decimal?)o.TotalAmount) ?? 0,
            RecentOrders = await _db.Orders.Include(o => o.User).OrderByDescending(o => o.CreatedAt).Take(6).ToListAsync(),
            LowStockProducts = await _db.Products.Include(p => p.Category).Where(p => p.StockQuantity <= 10).Take(6).ToListAsync()
        };

        return View(model);
    }
}
