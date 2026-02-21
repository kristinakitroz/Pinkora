using System.ComponentModel.DataAnnotations;

namespace Pinkora.Models;
// Represents an item in an order, linking a product to the order with quantity and price details.
public class OrderItem
{
    public int OrderItemId { get; set; }

    public int OrderId { get; set; }
    public Order? Order { get; set; }

    public int ProductId { get; set; }
    public Product? Product { get; set; }

    [Range(1, 1000)]
    public int Quantity { get; set; }

    [Range(0.01, 100000)]
    public decimal UnitPrice { get; set; }
}
