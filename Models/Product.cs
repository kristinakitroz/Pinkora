using System.ComponentModel.DataAnnotations;

namespace Pinkora.Models;

public class Product
{
    public int ProductId { get; set; }

    [Required, StringLength(120)]
    public string Name { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Description { get; set; }

    [Range(0.01, 100000)]
    public decimal Price { get; set; }

    [Range(0, 100000)]
    public int StockQty { get; set; }

    public bool IsActive { get; set; } = true;

    

    // FK
    public int CategoryId { get; set; }
    public Category? Category { get; set; }

    public int BrandId { get; set; }
    public Brand? Brand { get; set; }

    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    
    public ICollection<ProductImage> Images { get; set; } = new List<ProductImage>();

    public ICollection<ProductReview> ProductReviews { get; set; } = new List<ProductReview>();

    [StringLength(260)]
    public string? DocumentPath { get; set; }   // PDF 

}
