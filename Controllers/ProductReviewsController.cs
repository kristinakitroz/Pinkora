using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pinkora.Data;
using Pinkora.Models;
using System.Security.Claims;

namespace Pinkora.Controllers
{
    public class ProductReviewsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProductReviewsController(ApplicationDbContext context)
        {
            _context = context;
        }

       
        [HttpPost]
        [Authorize(Roles = "Customer")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int productId, int rating, string? comment, IFormFile? image, bool isAnonymous, string? displayName)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId)) return Challenge();

            string? imagePath = null;

            if (image != null && image.Length > 0)
            {
                var uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads/reviews");
                Directory.CreateDirectory(uploadPath);

                var fileName = Guid.NewGuid() + Path.GetExtension(image.FileName);
                var filePath = Path.Combine(uploadPath, fileName);

                using var stream = new FileStream(filePath, FileMode.Create);
                await image.CopyToAsync(stream);

                imagePath = "/uploads/reviews/" + fileName;
            }

            
            if (isAnonymous) displayName = null;

            var review = new ProductReview
            {
                ProductId = productId,
                UserId = userId,
                Rating = rating,
                Comment = comment,
                ImagePath = imagePath,
                CreatedAt = DateTime.UtcNow,
                IsAnonymous = isAnonymous,
                DisplayName = string.IsNullOrWhiteSpace(displayName) ? null : displayName.Trim()
            };

            _context.ProductReviews.Add(review);
            await _context.SaveChangesAsync();

            return RedirectToAction("Details", "Products", new { id = productId });
        }


        
        [HttpPost]
        [Authorize(Roles = "Customer,Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var review = await _context.ProductReviews.FindAsync(id);
            if (review == null) return NotFound();

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            
            if (!User.IsInRole("Admin") && review.UserId != userId)
                return Forbid();

            
            if (!string.IsNullOrEmpty(review.ImagePath))
            {
                var fullPath = Path.Combine(Directory.GetCurrentDirectory(),
                    "wwwroot", review.ImagePath.TrimStart('/'));

                if (System.IO.File.Exists(fullPath))
                    System.IO.File.Delete(fullPath);
            }

            var productId = review.ProductId;

            _context.ProductReviews.Remove(review);
            await _context.SaveChangesAsync();

            return RedirectToAction("Details", "Products", new { id = productId });
        }
    }
}
