using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ModernShop.Data;
using ModernShop.Models;
using ModernShop.ViewModels;

namespace ModernShop.Controllers;

[Authorize]
public class CheckoutController : Controller
{
    private readonly AppDbContext _db;

    public CheckoutController(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var items = await GetCartItemsAsync();
        if (!items.Any())
        {
            TempData["Error"] = "Your cart is empty.";
            return RedirectToAction("Index", "Cart");
        }

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var user = await _db.Users.FindAsync(userId);

        return View(new CheckoutViewModel
        {
            Items = items,
            CustomerName = user?.FullName ?? string.Empty,
            Phone = user?.PhoneNumber ?? string.Empty,
            ShippingAddress = user?.Address ?? string.Empty
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> PlaceOrder(CheckoutViewModel model)
    {
        var items = await GetCartItemsAsync();
        model.Items = items;

        if (!items.Any())
        {
            TempData["Error"] = "Your cart is empty.";
            return RedirectToAction("Index", "Cart");
        }

        if (!ModelState.IsValid)
        {
            return View("Index", model);
        }

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var order = new Order
        {
            UserId = userId,
            OrderNumber = $"MS-{DateTime.UtcNow:yyyyMMddHHmmss}",
            CustomerName = model.CustomerName,
            Phone = model.Phone,
            ShippingAddress = model.ShippingAddress,
            PaymentMethod = model.PaymentMethod,
            Status = "Pending",
            TotalAmount = model.Total,
            Items = items.Select(i => new OrderItem
            {
                ProductId = i.ProductId,
                ProductName = i.Product!.Name,
                ProductImageUrl = i.Product.ImageUrl,
                UnitPrice = i.Product.ActivePrice,
                Quantity = i.Quantity
            }).ToList()
        };

        foreach (var item in items)
        {
            if (item.Product != null)
            {
                item.Product.StockQuantity = Math.Max(0, item.Product.StockQuantity - item.Quantity);
            }
        }

        _db.Orders.Add(order);
        _db.CartItems.RemoveRange(items);
        await _db.SaveChangesAsync();

        return RedirectToAction("Success", new { id = order.Id });
    }

    public async Task<IActionResult> Success(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var order = await _db.Orders
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == id && o.UserId == userId);

        if (order == null)
        {
            return NotFound();
        }

        return View(order);
    }

    private async Task<IList<CartItem>> GetCartItemsAsync()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        return await _db.CartItems
            .Include(c => c.Product)
            .Where(c => c.UserId == userId)
            .ToListAsync();
    }
}
