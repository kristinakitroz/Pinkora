using System.ComponentModel.DataAnnotations;

namespace Pinkora.Models;

public class Category
{
    public int CategoryId { get; set; }

    [Required, StringLength(60)]
    public string Name { get; set; } = string.Empty;

    [StringLength(300)]
    public string? Description { get; set; }

    public ICollection<Product> Products { get; set; } = new List<Product>();
}
