using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using _2387701131_NguyenPhiPhuc_TH4.Helpers;
using _2387701131_NguyenPhiPhuc_TH4.Models;

namespace _2387701131_NguyenPhiPhuc_TH4.Controllers
{
    /// <summary>
    /// Controller quản lý giỏ hàng và đặt hàng (Bài 5).
    /// </summary>
    public class ShoppingCartController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private const string CartSessionKey = "ShoppingCart";

        public ShoppingCartController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        /// <summary>
        /// Thêm sản phẩm vào giỏ hàng.
        /// </summary>
        public IActionResult AddToCart(int productId, int quantity = 1)
        {
            // Lấy sản phẩm từ database
            var product = _context.Products.Find(productId);
            if (product == null)
            {
                return NotFound();
            }

            // Lấy giỏ hàng từ Session (hoặc tạo mới nếu chưa có)
            var cart = HttpContext.Session.GetObjectFromJson<ShoppingCart>(CartSessionKey) ?? new ShoppingCart();

            // Tạo CartItem từ thông tin sản phẩm
            var cartItem = new CartItem
            {
                ProductId = product.Id,
                Name = product.Name,
                ImageUrl = product.ImageUrl,
                Price = product.Price,
                Quantity = quantity
            };

            // Thêm vào giỏ và lưu lại Session
            cart.AddItem(cartItem);
            HttpContext.Session.SetObjectAsJson(CartSessionKey, cart);

            return RedirectToAction("Index");
        }

        /// <summary>
        /// Hiển thị trang giỏ hàng.
        /// </summary>
        public IActionResult Index()
        {
            var cart = HttpContext.Session.GetObjectFromJson<ShoppingCart>(CartSessionKey) ?? new ShoppingCart();
            return View(cart);
        }

        /// <summary>
        /// Xóa sản phẩm khỏi giỏ hàng.
        /// </summary>
        public IActionResult RemoveFromCart(int productId)
        {
            var cart = HttpContext.Session.GetObjectFromJson<ShoppingCart>(CartSessionKey);
            if (cart != null)
            {
                cart.RemoveItem(productId);
                HttpContext.Session.SetObjectAsJson(CartSessionKey, cart);
            }

            return RedirectToAction("Index");
        }

        /// <summary>
        /// Trang nhập thông tin đặt hàng (GET).
        /// </summary>
        [Authorize]
        [HttpGet]
        public IActionResult Checkout()
        {
            var cart = HttpContext.Session.GetObjectFromJson<ShoppingCart>(CartSessionKey);
            if (cart == null || !cart.Items.Any())
            {
                return RedirectToAction("Index");
            }

            return View(new Order());
        }

        /// <summary>
        /// Xử lý đặt hàng (POST).
        /// </summary>
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout(Order model)
        {
            var cart = HttpContext.Session.GetObjectFromJson<ShoppingCart>(CartSessionKey);
            if (cart == null || !cart.Items.Any())
            {
                return RedirectToAction("Index");
            }

            // Lấy UserId từ UserManager
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Index");
            }

            // Tạo đơn hàng
            var order = new Order
            {
                UserId = user.Id,
                OrderDate = DateTime.Now,
                TotalPrice = cart.Items.Sum(i => i.Price * i.Quantity),
                ShippingAddress = model.ShippingAddress,
                Notes = model.Notes
            };

            // Tạo chi tiết đơn hàng từ giỏ
            order.OrderDetails = cart.Items.Select(item => new OrderDetail
            {
                ProductId = item.ProductId,
                Quantity = item.Quantity,
                Price = item.Price
            }).ToList();

            // Lưu vào database
            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            // Xóa giỏ hàng trong Session
            HttpContext.Session.Remove(CartSessionKey);

            return RedirectToAction("OrderCompleted", new { id = order.Id });
        }

        /// <summary>
        /// Trang thông báo đặt hàng thành công.
        /// </summary>
        public IActionResult OrderCompleted(int id)
        {
            ViewBag.OrderId = id;
            return View();
        }
    }
}
