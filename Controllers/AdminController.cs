using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestorantDB.Models;
namespace RestorantDB.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly RestaurantDbContext _context;
        public AdminController(RestaurantDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            var users = await _context.Users.Include(u => u.Role).ToListAsync();
            
            return View(users);
        }
        public async Task<IActionResult> Delete(int id)
        {
             var user = await _context.Users.FindAsync(id);
    
            if (user != null)
            {
               _context.Users.Remove(user);
                await _context.SaveChangesAsync();
             }
        
    
            return RedirectToAction("Index");
        }
        [HttpGet]
        public async Task<IActionResult> EditRole(int id)
            {
                var user = await _context.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.Id == id);
                if (user == null)
                {
                    return NotFound();
                }
                ViewBag.Roles = await _context.Roles.ToListAsync();
                
                return View(user);
            }
        [HttpPost]
        public async Task<IActionResult> EditRole(int id, int roleId)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound();
            }
            user.RoleId = roleId;
            
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
        [HttpGet]
        public async Task<IActionResult> Reservations()
        {
            var reservations = await _context.Reservations
                                            .OrderBy(r => r.ReservationDate)
                                            .ToListAsync();
                                            
            return View(reservations);
        }
        [HttpPost]
        public async Task<IActionResult> DeleteReservation(int id)
        {
            var reservation = await _context.Reservations.FindAsync(id);
            
            if (reservation != null)
            {
                _context.Reservations.Remove(reservation);
                await _context.SaveChangesAsync();
            }
            
            return RedirectToAction("Reservations");
        }
        [HttpGet]
        public async Task<IActionResult> Orders()
        {
            var orders = await _context.Orders
                                    .Include(o => o.OrderDetails)
                                    .OrderByDescending(o => o.OrderDate)
                                    .ToListAsync();
            return View(orders);
        }
        [HttpPost]
        public async Task<IActionResult> UpdateOrderStatus(int id, string newStatus)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order != null)
            {
                order.Status = newStatus; // Yeni durumu ata
                await _context.SaveChangesAsync(); // SQL'e kaydet
            }
            return RedirectToAction("Orders"); // Sayfayı yenile
        }
    }
}


