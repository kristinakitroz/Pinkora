using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pinkora.Data;
using Pinkora.ViewModels;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using Pinkora.Models;


namespace Pinkora.Controllers
{
    [Authorize(Roles = "Customer")]
    public class CartController : Controller
    {
        private readonly ApplicationDbContext _context;
        private const string CartKey = "Cart";

        public CartController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Add(int id)
        {
            var product = await _context.Products
                .Include(p => p.Images)
                .FirstOrDefaultAsync(p => p.ProductId == id);

            if (product == null)
                return RedirectToAction("Index", "Products");

            var cart = HttpContext.Session.GetObject<List<CartItemVM>>(CartKey) ?? new List<CartItemVM>();

            var existing = cart.FirstOrDefault(c => c.ProductId == id);

            if (existing != null)
            {
                existing.Quantity++;
            }
            else
            {
                cart.Add(new CartItemVM
                {
                    ProductId = product.ProductId,
                    Name = product.Name,
                    Price = product.Price,
                    Quantity = 1,
                    ImagePath = product.Images.FirstOrDefault()?.ImagePath
                });
            }

            HttpContext.Session.SetObject(CartKey, cart);

            return RedirectToAction("Index");
        }

        public IActionResult Index()
        {
            var cart = HttpContext.Session.GetObject<List<CartItemVM>>(CartKey) ?? new List<CartItemVM>();
            return View(cart);
        }
        //izbrisi proizvod
        public IActionResult Remove(int id)
        {
            var cart = HttpContext.Session.GetObject<List<CartItemVM>>(CartKey) ?? new List<CartItemVM>();
            cart.RemoveAll(x => x.ProductId == id);
            HttpContext.Session.SetObject(CartKey, cart);
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Increase(int id)
        {
            var cart = HttpContext.Session.GetObject<List<CartItemVM>>(CartKey) ?? new List<CartItemVM>();
            var item = cart.FirstOrDefault(x => x.ProductId == id);
            if (item != null) item.Quantity++;
            HttpContext.Session.SetObject(CartKey, cart);
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Decrease(int id)
        {
            var cart = HttpContext.Session.GetObject<List<CartItemVM>>(CartKey) ?? new List<CartItemVM>();
            var item = cart.FirstOrDefault(x => x.ProductId == id);
            if (item != null)
            {
                item.Quantity--;
                if (item.Quantity <= 0)
                    cart.Remove(item);
            }
            HttpContext.Session.SetObject(CartKey, cart);
            return RedirectToAction(nameof(Index));
        }
        //iscisti cela korpa
        public IActionResult Clear()
        {
            HttpContext.Session.Remove(CartKey);
            return RedirectToAction(nameof(Index));
        }

        [Authorize]
        public IActionResult Checkout()
        {
            var cart = HttpContext.Session.GetObject<List<CartItemVM>>(CartKey) ?? new List<CartItemVM>();
            if (!cart.Any()) return RedirectToAction(nameof(Index));

            return View(new CheckoutVM());
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout(CheckoutVM vm)
        {
            var cart = HttpContext.Session.GetObject<List<CartItemVM>>(CartKey) ?? new List<CartItemVM>();
            if (!cart.Any()) return RedirectToAction(nameof(Index));

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId)) return Challenge();

            var order = new Order
            {
                UserId = userId,
                CreatedAt = DateTime.UtcNow,
                Status = OrderStatus.Pending,
                ShippingAddress = vm.ShippingAddress,
                Phone = vm.Phone,
                PaymentMethod = vm.PaymentMethod,
                FirstName = vm.FirstName,
                LastName = vm.LastName  

            };

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            foreach (var c in cart)
            {
                _context.OrderItems.Add(new OrderItem
                {
                    OrderId = order.OrderId,
                    ProductId = c.ProductId,
                    Quantity = c.Quantity,
                    UnitPrice = c.Price
                });

                
                var prod = await _context.Products.FindAsync(c.ProductId);
                if (prod != null) prod.StockQty = Math.Max(0, prod.StockQty - c.Quantity);
            }

            await _context.SaveChangesAsync();

            // clear cart
            HttpContext.Session.Remove(CartKey);

            return RedirectToAction("MyOrders", "Orders");
        }



    }
}
