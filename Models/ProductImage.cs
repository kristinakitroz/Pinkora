using System.ComponentModel.DataAnnotations;

namespace Pinkora.Models;

public class ProductImage
{
    public int ProductImageId { get; set; }

    public int ProductId { get; set; }
    public Product? Product { get; set; }

    [Required, StringLength(260)]
    public string ImagePath { get; set; } = string.Empty;
}
