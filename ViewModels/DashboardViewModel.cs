using ModernShop.Models;

namespace ModernShop.ViewModels;

public class DashboardViewModel
{
    public int ProductCount { get; set; }
    public int CategoryCount { get; set; }
    public int OrderCount { get; set; }
    public int CustomerCount { get; set; }
    public decimal Revenue { get; set; }
    public IList<Order> RecentOrders { get; set; } = new List<Order>();
    public IList<Product> LowStockProducts { get; set; } = new List<Product>();
}
