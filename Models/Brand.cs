using System.ComponentModel.DataAnnotations;

namespace Pinkora.Models;

public class Brand
{
    public int BrandId { get; set; }

    [Required, StringLength(60)]
    public string Name { get; set; } = string.Empty;

    [StringLength(60)]
    public string? Country { get; set; }

    public ICollection<Product> Products { get; set; } = new List<Product>();
    [StringLength(300)]
    public string? WebsiteUrl { get; set; }
}
