using System.ComponentModel.DataAnnotations;

namespace ModernShop.Models;

public class Product
{
    public int Id { get; set; }

    [Required, StringLength(140)]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(220)]
    public string ShortDescription { get; set; } = string.Empty;

    [Required, StringLength(2000)]
    public string Description { get; set; } = string.Empty;

    [Range(0, 1000000)]
    public decimal Price { get; set; }

    [Range(0, 1000000)]
    public decimal? DiscountPrice { get; set; }

    [Range(0, 100000)]
    public int StockQuantity { get; set; }

    [StringLength(700)]
    public string ImageUrl { get; set; } = string.Empty;

    public bool IsFeatured { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public int CategoryId { get; set; }

    public Category? Category { get; set; }

    public decimal ActivePrice => DiscountPrice.HasValue && DiscountPrice.Value > 0 ? DiscountPrice.Value : Price;
}
