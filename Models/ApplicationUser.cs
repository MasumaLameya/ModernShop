using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace ModernShop.Models;

public class ApplicationUser : IdentityUser
{
    [StringLength(80)]
    public string FirstName { get; set; } = string.Empty;

    [StringLength(80)]
    public string LastName { get; set; } = string.Empty;

    [StringLength(300)]
    public string Address { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public string FullName => $"{FirstName} {LastName}".Trim();
}
