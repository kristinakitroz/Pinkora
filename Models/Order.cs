using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace Pinkora.Models;

public class Order
{
    public int OrderId { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public OrderStatus Status { get; set; } = OrderStatus.Pending;

    [StringLength(120)]
    public string? ShippingAddress { get; set; }

    [StringLength(30)]
    public string? Phone { get; set; }

    // Customer = Identity user
    //sekoja naracka pripajga na eden registriran korisnik
    [Required]
    public string UserId { get; set; } = string.Empty;
    public IdentityUser? User { get; set; }

    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();

    public string PaymentMethod { get; set; } = "Cash";

    [Required, StringLength(60)]
    public string FirstName { get; set; } = string.Empty;

    [Required, StringLength(60)]
    public string LastName { get; set; } = string.Empty;


}
