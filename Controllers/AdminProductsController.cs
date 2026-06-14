using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ModernShop.Data;
using ModernShop.Models;
using ModernShop.ViewModels;

namespace ModernShop.Controllers;

[Authorize(Roles = "Admin")]
public class AdminProductsController : Controller
{
    private readonly AppDbContext _db;
    private readonly IWebHostEnvironment _environment;

    public AdminProductsController(AppDbContext db, IWebHostEnvironment environment)
    {
        _db = db;
        _environment = environment;
    }

    public async Task<IActionResult> Index(string? search)
    {
        var query = _db.Products.Include(p => p.Category).AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(p => p.Name.Contains(search));
        }

        ViewBag.Search = search;
        return View(await query.OrderByDescending(p => p.CreatedAt).ToListAsync());
    }

    public async Task<IActionResult> Create()
    {
        return View(await PrepareFormAsync(new ProductFormViewModel()));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProductFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(await PrepareFormAsync(model));
        }

        var product = new Product();
        await MapFormToProductAsync(model, product);
        _db.Products.Add(product);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Product created.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var product = await _db.Products.FindAsync(id);
        if (product == null)
        {
            return NotFound();
        }

        var model = new ProductFormViewModel
        {
            Id = product.Id,
            Name = product.Name,
            ShortDescription = product.ShortDescription,
            Description = product.Description,
            Price = product.Price,
            DiscountPrice = product.DiscountPrice,
            StockQuantity = product.StockQuantity,
            ImageUrl = product.ImageUrl,
            IsFeatured = product.IsFeatured,
            IsActive = product.IsActive,
            CategoryId = product.CategoryId
        };

        return View(await PrepareFormAsync(model));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(ProductFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(await PrepareFormAsync(model));
        }

        var product = await _db.Products.FindAsync(model.Id);
        if (product == null)
        {
            return NotFound();
        }

        await MapFormToProductAsync(model, product);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Product updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var product = await _db.Products.FindAsync(id);
        if (product != null)
        {
            _db.Products.Remove(product);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Product deleted.";
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task<ProductFormViewModel> PrepareFormAsync(ProductFormViewModel model)
    {
        model.Categories = await _db.Categories
            .OrderBy(c => c.DisplayOrder)
            .Select(c => new SelectListItem(c.Name, c.Id.ToString()))
            .ToListAsync();
        return model;
    }

    private async Task MapFormToProductAsync(ProductFormViewModel model, Product product)
    {
        product.Name = model.Name;
        product.ShortDescription = model.ShortDescription;
        product.Description = model.Description;
        product.Price = model.Price;
        product.DiscountPrice = model.DiscountPrice;
        product.StockQuantity = model.StockQuantity;
        product.CategoryId = model.CategoryId;
        product.IsFeatured = model.IsFeatured;
        product.IsActive = model.IsActive;

        if (model.ImageFile != null && model.ImageFile.Length > 0)
        {
            product.ImageUrl = await SaveImageAsync(model.ImageFile);
        }
        else if (!string.IsNullOrWhiteSpace(model.ImageUrl))
        {
            product.ImageUrl = model.ImageUrl;
        }
    }

    private async Task<string> SaveImageAsync(IFormFile file)
    {
        var uploads = Path.Combine(_environment.WebRootPath, "images", "products");
        Directory.CreateDirectory(uploads);

        var extension = Path.GetExtension(file.FileName);
        var fileName = $"{Guid.NewGuid():N}{extension}";
        var path = Path.Combine(uploads, fileName);

        await using var stream = System.IO.File.Create(path);
        await file.CopyToAsync(stream);
        return $"/images/products/{fileName}";
    }
}
