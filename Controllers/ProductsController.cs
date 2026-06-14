using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ModernShop.Data;
using ModernShop.ViewModels;

namespace ModernShop.Controllers;

public class ProductsController : Controller
{
    private readonly AppDbContext _db;

    public ProductsController(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index(string? search, int? categoryId, string sort = "newest")
    {
        var query = _db.Products
            .Include(p => p.Category)
            .Where(p => p.IsActive && p.Category != null && p.Category.IsActive);

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(p => p.Name.Contains(search) || p.ShortDescription.Contains(search));
        }

        if (categoryId.HasValue)
        {
            query = query.Where(p => p.CategoryId == categoryId.Value);
        }

        query = sort switch
        {
            "price_low" => query.OrderBy(p => p.DiscountPrice ?? p.Price),
            "price_high" => query.OrderByDescending(p => p.DiscountPrice ?? p.Price),
            "name" => query.OrderBy(p => p.Name),
            _ => query.OrderByDescending(p => p.CreatedAt)
        };

        var model = new ProductListViewModel
        {
            Products = await query.ToListAsync(),
            Categories = await _db.Categories.Where(c => c.IsActive).OrderBy(c => c.DisplayOrder).ToListAsync(),
            Search = search,
            CategoryId = categoryId,
            Sort = sort
        };

        return View(model);
    }

    public async Task<IActionResult> Details(int id)
    {
        var product = await _db.Products
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Id == id && p.IsActive);

        if (product == null)
        {
            return NotFound();
        }

        ViewBag.Related = await _db.Products
            .Include(p => p.Category)
            .Where(p => p.IsActive && p.CategoryId == product.CategoryId && p.Id != product.Id)
            .Take(3)
            .ToListAsync();

        return View(product);
    }
}
