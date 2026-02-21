using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace Pinkora.Models;

public class ProductReview
{
    public int ProductReviewId { get; set; }

    public int ProductId { get; set; }
    public Product? Product { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;
    public IdentityUser? User { get; set; }

    [Range(1, 5)]
    public int Rating { get; set; }

    [StringLength(600)]
    public string? Comment { get; set; }


    [StringLength(260)]
    public string? ImagePath { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [StringLength(120)]
    public string? DisplayName { get; set; }   

    public bool IsAnonymous { get; set; } = true;
}
