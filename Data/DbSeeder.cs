using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ModernShop.Models;

namespace ModernShop.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        var db = services.GetRequiredService<AppDbContext>();
        await db.Database.EnsureCreatedAsync();

        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

        foreach (var role in new[] { "Admin", "Customer" })
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        await EnsureUserAsync(userManager, "admin@modernshop.com", "Admin@123", "Modern", "Admin", "Admin");
        await EnsureUserAsync(userManager, "user@modernshop.com", "User@123", "Demo", "Customer", "Customer");

        if (!await db.Categories.AnyAsync())
        {
            var categories = new List<Category>
            {
                new() { Name = "Smart Tech", Description = "Everyday electronics and desk essentials.", DisplayOrder = 1 },
                new() { Name = "Lifestyle", Description = "Minimal accessories for daily use.", DisplayOrder = 2 },
                new() { Name = "Home", Description = "Clean objects for a calmer home.", DisplayOrder = 3 },
                new() { Name = "Travel", Description = "Lightweight pieces for movement.", DisplayOrder = 4 }
            };

            db.Categories.AddRange(categories);
            await db.SaveChangesAsync();
        }

        if (!await db.Products.AnyAsync())
        {
            var smartTech = await db.Categories.FirstAsync(c => c.Name == "Smart Tech");
            var lifestyle = await db.Categories.FirstAsync(c => c.Name == "Lifestyle");
            var home = await db.Categories.FirstAsync(c => c.Name == "Home");
            var travel = await db.Categories.FirstAsync(c => c.Name == "Travel");

            db.Products.AddRange(
                new Product
                {
                    Name = "Aura Wireless Headphones",
                    ShortDescription = "Noise-softened listening with all-day comfort.",
                    Description = "Premium wireless headphones with soft ear cups, strong battery life, and a clean minimal finish for work, study, and travel.",
                    Price = 7200,
                    DiscountPrice = 6490,
                    StockQuantity = 28,
                    IsFeatured = true,
                    CategoryId = smartTech.Id,
                    ImageUrl = "https://images.unsplash.com/photo-1505740420928-5e560c06d30e?auto=format&fit=crop&w=1200&q=80"
                },
                new Product
                {
                    Name = "Slate Desk Lamp",
                    ShortDescription = "Warm dimmable light for focused evenings.",
                    Description = "A compact LED desk lamp with dimming control, weighted base, and a soft warm beam designed for long work sessions.",
                    Price = 3850,
                    DiscountPrice = 3290,
                    StockQuantity = 34,
                    IsFeatured = true,
                    CategoryId = home.Id,
                    ImageUrl = "https://images.unsplash.com/photo-1507473885765-e6ed057f782c?auto=format&fit=crop&w=1200&q=80"
                },
                new Product
                {
                    Name = "Nomad Carry Pack",
                    ShortDescription = "A sharp daily bag with smart compartments.",
                    Description = "Weather-resistant carry pack with laptop sleeve, quick-access front section, and padded straps for daily commute.",
                    Price = 5400,
                    DiscountPrice = 4890,
                    StockQuantity = 19,
                    IsFeatured = true,
                    CategoryId = travel.Id,
                    ImageUrl = "https://images.unsplash.com/photo-1553062407-98eeb64c6a62?auto=format&fit=crop&w=1200&q=80"
                },
                new Product
                {
                    Name = "Minimal Steel Bottle",
                    ShortDescription = "Keeps drinks cold or warm through the day.",
                    Description = "Double-wall insulated bottle with matte finish, leak-proof cap, and a clean silhouette for office or gym.",
                    Price = 1650,
                    DiscountPrice = 1390,
                    StockQuantity = 45,
                    IsFeatured = false,
                    CategoryId = lifestyle.Id,
                    ImageUrl = "https://images.unsplash.com/photo-1602143407151-7111542de6e8?auto=format&fit=crop&w=1200&q=80"
                },
                new Product
                {
                    Name = "Core Smart Watch",
                    ShortDescription = "Health tracking in a refined everyday body.",
                    Description = "Lightweight smart watch with activity tracking, notifications, sleep insights, and a bright always-ready display.",
                    Price = 8900,
                    DiscountPrice = 7990,
                    StockQuantity = 22,
                    IsFeatured = true,
                    CategoryId = smartTech.Id,
                    ImageUrl = "https://images.unsplash.com/photo-1523275335684-37898b6baf30?auto=format&fit=crop&w=1200&q=80"
                },
                new Product
                {
                    Name = "Linen Storage Set",
                    ShortDescription = "Soft storage boxes for shelves and wardrobes.",
                    Description = "Three-piece fabric storage set for clothes, accessories, and home essentials with reinforced handles.",
                    Price = 2400,
                    DiscountPrice = 2100,
                    StockQuantity = 31,
                    IsFeatured = false,
                    CategoryId = home.Id,
                    ImageUrl = "https://images.unsplash.com/photo-1586023492125-27b2c045efd7?auto=format&fit=crop&w=1200&q=80"
                }
            );

            await db.SaveChangesAsync();
        }
    }

    private static async Task EnsureUserAsync(UserManager<ApplicationUser> userManager, string email, string password, string firstName, string lastName, string role)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user == null)
        {
            user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                FirstName = firstName,
                LastName = lastName,
                PhoneNumber = "+8801000000000",
                Address = "Dhaka, Bangladesh"
            };

            await userManager.CreateAsync(user, password);
        }

        if (!await userManager.IsInRoleAsync(user, role))
        {
            await userManager.AddToRoleAsync(user, role);
        }
    }
}
