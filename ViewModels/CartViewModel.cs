using ModernShop.Models;

namespace ModernShop.ViewModels;

public class CartViewModel
{
    public IList<CartItem> Items { get; set; } = new List<CartItem>();
    public decimal Subtotal => Items.Sum(i => (i.Product?.ActivePrice ?? 0) * i.Quantity);
    public decimal Shipping => Items.Any() ? 120 : 0;
    public decimal Total => Subtotal + Shipping;
}
