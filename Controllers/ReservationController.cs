using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestorantDB.Models;
using System.Security.Claims;
namespace RestorantDB.Controllers
{
    [Authorize] 
    public class ReservationController : Controller
    {
        private readonly RestaurantDbContext _context;
        public ReservationController(RestaurantDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var doluMasalar = await _context.Reservations
                                            .Select(r => r.TableNo)
                                            .ToListAsync();
            ViewBag.DoluMasalar = doluMasalar;
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> BookTable(Reservation model)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login", "Account");
            }
            model.UserId = int.Parse(userId);
            
            bool isTableTaken = await _context.Reservations.AnyAsync(r => r.TableNo == model.TableNo);
            if (isTableTaken)
            {
                TempData["Error"] = "Bu masa maalesef az önce başkası tarafından rezerve edildi!";
                return RedirectToAction("Index");
            }
            _context.Reservations.Add(model);
            await _context.SaveChangesAsync();
            TempData["Success"] = $"{model.TableNo} numaralı masa adınıza başarıyla rezerve edilmiştir!";
            
            return RedirectToAction("Index");
        }
        [HttpGet]
        public async Task<IActionResult> MyReservations()
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            
            if (string.IsNullOrEmpty(userIdStr))
            {
                return RedirectToAction("Login", "Account");
            }
            int currentUserId = int.Parse(userIdStr);
            var myReservations = await _context.Reservations
                                            .Where(r => r.UserId == currentUserId)
                                            .OrderBy(r => r.ReservationDate)
                                            .ToListAsync();
            return View(myReservations);
        }
    }
}


