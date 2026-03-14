using Microsoft.AspNetCore.Mvc;
using RestorantDB.Models;
using System.Text.Json; // Veriyi hafızaya yazmak için gerekli
using System.Security.Claims;
namespace RestorantDB.Controllers
{
    public class CartController : Controller
    {
        private readonly RestaurantDbContext _context;
        public CartController(RestaurantDbContext context)
        {
            _context = context;
        }
        [HttpPost]
        public IActionResult AddToCart(int productId)
        {
            var product = _context.Products.Find(productId);
            if (product == null) return NotFound();
            var cartJson = HttpContext.Session.GetString("Cart");
            List<CartItem> cart;
            if (cartJson == null)
            {
                cart = new List<CartItem>(); // Yoksa yepyeni boş bir sepet oluştur
            }
            else
            {
                cart = JsonSerializer.Deserialize<List<CartItem>>(cartJson) ?? new List<CartItem>();
            }
            var existingItem = cart.FirstOrDefault(c => c.ProductId == productId);
            if (existingItem != null)
            {
                existingItem.Quantity++;
            }
            else
            {
                cart.Add(new CartItem 
                { 
                    ProductId = product.Id, 
                    ProductName = product.Name, 
                    Price = product.Price, 
                    Quantity = 1, 
                    ImageUrl = product.ImageUrl 
                });
            }
            HttpContext.Session.SetString("Cart", JsonSerializer.Serialize(cart));
            TempData["Success"] = $"{product.Name} sepete eklendi!";
            return RedirectToAction("Menu", "Home");
        }
        [HttpGet]
        public IActionResult Index()
        {
            var cartJson = HttpContext.Session.GetString("Cart");
            List<CartItem> cart = new List<CartItem>();
            if (cartJson != null)
            {
                cart = JsonSerializer.Deserialize<List<CartItem>>(cartJson) ?? new List<CartItem>();
            }
            return View(cart);
        }
    [HttpPost]
    public IActionResult RemoveFromCart(int productId)
    {
        var cartJson = HttpContext.Session.GetString("Cart");
        if (cartJson != null)
        {
            var cart = JsonSerializer.Deserialize<List<CartItem>>(cartJson) ?? new List<CartItem>();
            
            var itemToRemove = cart.FirstOrDefault(c => c.ProductId == productId);
            if (itemToRemove != null)
            {
                cart.Remove(itemToRemove); // Listeden uçur
                
                HttpContext.Session.SetString("Cart", JsonSerializer.Serialize(cart));
            }
        }
        
        return RedirectToAction("Index");
    }
    [Microsoft.AspNetCore.Authorization.Authorize] 
    [HttpPost]
    public async Task<IActionResult> Checkout()
    {
        var cartJson = HttpContext.Session.GetString("Cart");
        if (cartJson == null) return RedirectToAction("Index");
        var cart = JsonSerializer.Deserialize<List<CartItem>>(cartJson) ?? new List<CartItem>();
        if (!cart.Any()) return RedirectToAction("Index");
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userIdStr) || !int.TryParse(userIdStr, out int currentUserId))
        {
            TempData["Error"] = "Kullanıcı kimliği bulunamadı. Lütfen tekrar giriş yapın.";
            return RedirectToAction("Index");
        }
        var newOrder = new Order
        {
            UserId = currentUserId,
            OrderDate = DateTime.Now,
            TotalPrice = cart.Sum(c => c.TotalPrice), // Sepetteki genel toplamı hesapla
            Status = "Hazırlanıyor" // İlk sipariş düştüğünde durumu budur
        };
        _context.Orders.Add(newOrder);
        await _context.SaveChangesAsync(); 
        foreach (var item in cart)
        {
            var orderDetail = new OrderDetail
            {
                OrderId = newOrder.Id, // Bağlantı noktası burası!
                ProductId = item.ProductId,
                ProductName = item.ProductName, // Tabloda rahat okumak için
                Quantity = item.Quantity,
                UnitPrice = item.Price
            };
            _context.OrderDetails.Add(orderDetail);
        }
        await _context.SaveChangesAsync();
        HttpContext.Session.Remove("Cart"); 
        
        TempData["Success"] = "Siparişiniz başarıyla alındı! Şeflerimiz hazırlıklara başladı. 🍕";
        
        return RedirectToAction("Menu", "Home"); 
    }
    }
}


