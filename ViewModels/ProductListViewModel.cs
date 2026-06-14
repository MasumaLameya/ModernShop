using ModernShop.Models;

namespace ModernShop.ViewModels;

public class ProductListViewModel
{
    public IEnumerable<Product> Products { get; set; } = new List<Product>();
    public IEnumerable<Category> Categories { get; set; } = new List<Category>();
    public string? Search { get; set; }
    public int? CategoryId { get; set; }
    public string Sort { get; set; } = "newest";
}
