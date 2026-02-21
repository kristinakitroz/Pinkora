using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pinkora.Data;
using Pinkora.Models;
using System.Linq;
using System.Threading.Tasks;

namespace Pinkora.Controllers
{
    public class BrandsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BrandsController(ApplicationDbContext context)
        {
            _context = context;
        }

        //  GET: Brands (public - Customer + Admin)
        public async Task<IActionResult> Index(string? searchString)
        {
            var q = _context.Brands.AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchString))
                q = q.Where(b => b.Name.Contains(searchString));

            ViewBag.SearchString = searchString;

            return View(await q.OrderBy(b => b.Name).ToListAsync());
        }

        //  GET: Brands/Details/5 (public - Customer + Admin)
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var brand = await _context.Brands.FirstOrDefaultAsync(m => m.BrandId == id);
            if (brand == null) return NotFound();

            return View(brand);
        }

        //  GET: Brands/Create (Admin only)
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View();
        }

        //  POST: Brands/Create (Admin only)
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("BrandId,Name,Country,WebsiteUrl")] Brand brand)
        {
            if (ModelState.IsValid)
            {
                if (!string.IsNullOrWhiteSpace(brand.WebsiteUrl) &&
                    !brand.WebsiteUrl.StartsWith("http://") &&
                    !brand.WebsiteUrl.StartsWith("https://"))
                {
                    brand.WebsiteUrl = "https://" + brand.WebsiteUrl;
                }

                _context.Add(brand);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(brand);
        }

        //  GET: Brands/Edit/5 (Admin only)
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var brand = await _context.Brands.FindAsync(id);
            if (brand == null) return NotFound();

            return View(brand);
        }

        //  POST: Brands/Edit/5 (Admin only)
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("BrandId,Name,Country,WebsiteUrl")] Brand brand)
        {
            if (id != brand.BrandId) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    if (!string.IsNullOrWhiteSpace(brand.WebsiteUrl) &&
                        !brand.WebsiteUrl.StartsWith("http://") &&
                        !brand.WebsiteUrl.StartsWith("https://"))
                    {
                        brand.WebsiteUrl = "https://" + brand.WebsiteUrl;
                    }

                    _context.Update(brand);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BrandExists(brand.BrandId)) return NotFound();
                    throw;
                }

                return RedirectToAction(nameof(Index));
            }

            return View(brand);
        }

        //  GET: Brands/Delete/5 (Admin only)
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var brand = await _context.Brands.FirstOrDefaultAsync(m => m.BrandId == id);
            if (brand == null) return NotFound();

            return View(brand);
        }

        //  POST: Brands/Delete/5 (Admin only)
        [Authorize(Roles = "Admin")]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var brand = await _context.Brands.FindAsync(id);
            if (brand != null)
            {
                _context.Brands.Remove(brand);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private bool BrandExists(int id)
        {
            return _context.Brands.Any(e => e.BrandId == id);
        }
    }
}