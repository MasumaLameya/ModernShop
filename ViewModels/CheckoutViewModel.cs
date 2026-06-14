using System.ComponentModel.DataAnnotations;
using ModernShop.Models;

namespace ModernShop.ViewModels;

public class CheckoutViewModel
{
    [Required, StringLength(120)]
    public string CustomerName { get; set; } = string.Empty;

    [Required, Phone, StringLength(40)]
    public string Phone { get; set; } = string.Empty;

    [Required, StringLength(300)]
    public string ShippingAddress { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string PaymentMethod { get; set; } = "Cash on Delivery";

    public IList<CartItem> Items { get; set; } = new List<CartItem>();
    public decimal Subtotal => Items.Sum(i => (i.Product?.ActivePrice ?? 0) * i.Quantity);
    public decimal Shipping => Items.Any() ? 120 : 0;
    public decimal Total => Subtotal + Shipping;
}
