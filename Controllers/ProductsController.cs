using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Pinkora.Data;
using Pinkora.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Authorization;


namespace Pinkora.Controllers
{
    public class ProductsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProductsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Products
        [AllowAnonymous]
        public async Task<IActionResult> Index(string? searchString, int? categoryId, int? brandId, decimal? minPrice, decimal? maxPrice)
        {
            var productsQuery = _context.Products
                .Include(p => p.Brand)
                .Include(p => p.Category)
                .Include(p => p.Images)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchString))
                productsQuery = productsQuery.Where(p => p.Name.Contains(searchString));

            if (categoryId.HasValue && categoryId.Value > 0)
                productsQuery = productsQuery.Where(p => p.CategoryId == categoryId.Value);

            if (brandId.HasValue && brandId.Value > 0)
                productsQuery = productsQuery.Where(p => p.BrandId == brandId.Value);

            if (minPrice.HasValue)
                productsQuery = productsQuery.Where(p => p.Price >= minPrice.Value);

            if (maxPrice.HasValue)
                productsQuery = productsQuery.Where(p => p.Price <= maxPrice.Value);

            
            ViewBag.SearchString = searchString;
            ViewBag.CategoryId = categoryId;
            ViewBag.BrandId = brandId;
            ViewBag.MinPrice = minPrice;
            ViewBag.MaxPrice = maxPrice;

           
            ViewBag.Categories = await _context.Categories.OrderBy(c => c.Name).ToListAsync();
            ViewBag.Brands = await _context.Brands.OrderBy(b => b.Name).ToListAsync();

            return View(await productsQuery.ToListAsync());
        }


        // GET: Products/Details/5
        [AllowAnonymous]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var product = await _context.Products
      .Include(p => p.Category)
      .Include(p => p.Brand)
      .Include(p => p.Images)
      .Include(p => p.ProductReviews)
          .ThenInclude(r => r.User)
      .FirstOrDefaultAsync(m => m.ProductId == id);

            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        // GET: Products/Create
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            ViewData["BrandId"] = new SelectList(_context.Brands, "BrandId", "Name");
            ViewData["CategoryId"] = new SelectList(_context.Categories, "CategoryId", "Name");
            return View();
        }

        // POST: Products/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("ProductId,Name,Description,Price,StockQty,IsActive,CategoryId,BrandId,DocumentPath")] Product product,
            List<IFormFile>? files,
            IFormFile? pdfFile)
        {
            if (ModelState.IsValid)
            {
                
                _context.Add(product);
                await _context.SaveChangesAsync();

                
                if (pdfFile != null && pdfFile.Length > 0)
                {
                    var ext = Path.GetExtension(pdfFile.FileName).ToLowerInvariant();
                    if (ext != ".pdf")
                    {
                        ModelState.AddModelError("", "Only PDF files are allowed.");
                        ViewData["BrandId"] = new SelectList(_context.Brands, "BrandId", "Name", product.BrandId);
                        ViewData["CategoryId"] = new SelectList(_context.Categories, "CategoryId", "Name", product.CategoryId);
                        return View(product);
                    }

                    
                    if (pdfFile.Length > 10 * 1024 * 1024)
                    {
                        ModelState.AddModelError("", "PDF must be under 10MB.");
                        ViewData["BrandId"] = new SelectList(_context.Brands, "BrandId", "Name", product.BrandId);
                        ViewData["CategoryId"] = new SelectList(_context.Categories, "CategoryId", "Name", product.CategoryId);
                        return View(product);
                    }

                    var docsPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads/productdocs");
                    Directory.CreateDirectory(docsPath);

                    var pdfName = $"{Guid.NewGuid()}.pdf";
                    var pdfSavePath = Path.Combine(docsPath, pdfName);

                    using (var stream = new FileStream(pdfSavePath, FileMode.Create))
                    {
                        await pdfFile.CopyToAsync(stream);
                    }

                    product.DocumentPath = "/uploads/productdocs/" + pdfName;

                    
                    _context.Update(product);
                    await _context.SaveChangesAsync();
                }

                
                if (files != null && files.Count > 0)
                {
                    var uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads/products");
                    Directory.CreateDirectory(uploadPath);

                    foreach (var file in files)
                    {
                        if (file.Length > 0)
                        {
                            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                            var filePath = Path.Combine(uploadPath, fileName);

                            using (var stream = new FileStream(filePath, FileMode.Create))
                            {
                                await file.CopyToAsync(stream);
                            }

                            var productImage = new ProductImage
                            {
                                ProductId = product.ProductId,
                                ImagePath = "/uploads/products/" + fileName
                            };

                            _context.ProductImages.Add(productImage);
                        }
                    }

                    await _context.SaveChangesAsync();
                }

                return RedirectToAction(nameof(Index));
            }

            ViewData["BrandId"] = new SelectList(_context.Brands, "BrandId", "Name", product.BrandId);
            ViewData["CategoryId"] = new SelectList(_context.Categories, "CategoryId", "Name", product.CategoryId);
            return View(product);
        }


        // GET: Products/Edit/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            
            var product = await _context.Products
     .Include(p => p.Images)
     .FirstOrDefaultAsync(p => p.ProductId == id);

            if (product == null)
            {
                return NotFound();
            }
            ViewData["BrandId"] = new SelectList(_context.Brands, "BrandId", "Name", product.BrandId);
            ViewData["CategoryId"] = new SelectList(_context.Categories, "CategoryId", "Name", product.CategoryId);
            return View(product);
        }

        // POST: Products/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(
    int id,
    [Bind("ProductId,Name,Description,Price,StockQty,IsActive,CategoryId,BrandId")] Product product,
    List<IFormFile>? files,
    IFormFile? pdfFile)
        {
            if (id != product.ProductId) return NotFound();

            if (!ModelState.IsValid)
            {
                ViewData["BrandId"] = new SelectList(_context.Brands, "BrandId", "Name", product.BrandId);
                ViewData["CategoryId"] = new SelectList(_context.Categories, "CategoryId", "Name", product.CategoryId);
                return View(product);
            }

            var dbProduct = await _context.Products.FirstOrDefaultAsync(p => p.ProductId == id);
            if (dbProduct == null) return NotFound();

            try
            {
                
                dbProduct.Name = product.Name;
                dbProduct.Description = product.Description;
                dbProduct.Price = product.Price;
                dbProduct.StockQty = product.StockQty;
                dbProduct.IsActive = product.IsActive;
                dbProduct.CategoryId = product.CategoryId;
                dbProduct.BrandId = product.BrandId;

                
                if (pdfFile != null && pdfFile.Length > 0)
                {
                    var ext = Path.GetExtension(pdfFile.FileName).ToLowerInvariant();
                    if (ext != ".pdf")
                    {
                        ModelState.AddModelError("", "Only PDF files are allowed.");
                        ViewData["BrandId"] = new SelectList(_context.Brands, "BrandId", "Name", product.BrandId);
                        ViewData["CategoryId"] = new SelectList(_context.Categories, "CategoryId", "Name", product.CategoryId);
                        return View(product);
                    }

                    if (pdfFile.Length > 10 * 1024 * 1024) 
                    {
                        ModelState.AddModelError("", "PDF must be under 10MB.");
                        ViewData["BrandId"] = new SelectList(_context.Brands, "BrandId", "Name", product.BrandId);
                        ViewData["CategoryId"] = new SelectList(_context.Categories, "CategoryId", "Name", product.CategoryId);
                        return View(product);
                    }

                    var docsPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads/productdocs");
                    Directory.CreateDirectory(docsPath);

                    var newPdfName = $"{Guid.NewGuid()}.pdf";
                    var newPdfPath = Path.Combine(docsPath, newPdfName);

                    using (var stream = new FileStream(newPdfPath, FileMode.Create))
                    {
                        await pdfFile.CopyToAsync(stream);
                    }

                    
                    if (!string.IsNullOrWhiteSpace(dbProduct.DocumentPath))
                    {
                        var oldPhysical = Path.Combine(
                            Directory.GetCurrentDirectory(),
                            "wwwroot",
                            dbProduct.DocumentPath.TrimStart('/').Replace("/", Path.DirectorySeparatorChar.ToString())
                        );

                        if (System.IO.File.Exists(oldPhysical))
                            System.IO.File.Delete(oldPhysical);
                    }

                    dbProduct.DocumentPath = "/uploads/productdocs/" + newPdfName;
                }

                
                if (files != null && files.Count > 0)
                {
                    var uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads/products");
                    Directory.CreateDirectory(uploadPath);

                    foreach (var file in files)
                    {
                        if (file.Length > 0)
                        {
                            var fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
                            var filePath = Path.Combine(uploadPath, fileName);

                            using (var stream = new FileStream(filePath, FileMode.Create))
                            {
                                await file.CopyToAsync(stream);
                            }

                            _context.ProductImages.Add(new ProductImage
                            {
                                ProductId = dbProduct.ProductId,
                                ImagePath = "/uploads/products/" + fileName
                            });
                        }
                    }
                }

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ProductExists(product.ProductId)) return NotFound();
                throw;
            }
        }

        // GET: Products/Delete/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products
                .Include(p => p.Brand)
                .Include(p => p.Category)
                .FirstOrDefaultAsync(m => m.ProductId == id);
            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        // POST: Products/Delete/5
        [Authorize(Roles = "Admin")]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var product = await _context.Products
                .Include(p => p.Images)
                .FirstOrDefaultAsync(p => p.ProductId == id);

            if (product == null)
                return RedirectToAction(nameof(Index));

            
            foreach (var img in product.Images)
            {
                var fullPath = Path.Combine(Directory.GetCurrentDirectory(),
                    "wwwroot", img.ImagePath.TrimStart('/'));

                if (System.IO.File.Exists(fullPath))
                {
                    System.IO.File.Delete(fullPath);
                }
            }

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // DELETE IMAGE
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> DeleteImage(int id)
        {
            var image = await _context.ProductImages.FindAsync(id);

            if (image == null)
                return NotFound();

            //delete file od folder
            var fullPath = Path.Combine(Directory.GetCurrentDirectory(),
                "wwwroot", image.ImagePath.TrimStart('/'));

            if (System.IO.File.Exists(fullPath))
            {
                System.IO.File.Delete(fullPath);
            }

            _context.ProductImages.Remove(image);
            await _context.SaveChangesAsync();

            return RedirectToAction("Edit", new { id = image.ProductId });
        }
        private bool ProductExists(int id)
        {
            return _context.Products.Any(e => e.ProductId == id);
        }

    }
}
