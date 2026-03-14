using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using RestorantDB.Models;
namespace RestorantDB.Controllers
{
    public class AccountController:Controller
    {
        private readonly RestaurantDbContext _context;
        public AccountController(RestaurantDbContext context)
        {
            _context = context;
        }
        private bool TcDogrula(string tcKimlikNo)
        {
            if (tcKimlikNo.Length != 11 || !long.TryParse(tcKimlikNo, out _)) return false;
            int[] haneler = tcKimlikNo.Select(c => int.Parse(c.ToString())).ToArray();
            int tekToplam = haneler[0] + haneler[2] + haneler[4] + haneler[6] + haneler[8];
            int ciftToplam = haneler[1] + haneler[3] + haneler[5] + haneler[7];
            int hane10 = ((tekToplam * 7) - ciftToplam) % 10;
            if (hane10 != haneler[9]) return false;
            int toplam10 = haneler.Take(10).Sum();
            if (toplam10 % 10 != haneler[10]) return false;
            return true;
        }
        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel? model)
        {
            if (model == null)
            {
                return BadRequest("Model cannot be null");
            }
            if (string.IsNullOrEmpty(model.TcNo) || !TcDogrula(model.TcNo))
            {
                ModelState.AddModelError("TcNo", "TC Kimlik Numarası algoritmik olarak geçersizdir!");
            }
            if (ModelState.IsValid)
            {
                if (_context.Users.Any(u => u.Email == model.Email || u.TcNo == model.TcNo))
                {
                    ViewBag.Error = "Bu E-posta veya TC zaten kayıtlı!";
                    return View(model);
                }
                var user = new User
                {
                    Email = model.Email,
                    Password = model.Password, // Gerçek projede hashlenmeli ama hoca istememiş
                    TcNo = model.TcNo,
                    DogumYeriIl = model.DogumYeriIl,
                    DogumYeriIlce = model.DogumYeriIlce,
                    RoleId = 2 // Varsayılan olarak 'Kullanıcı' rolü (Önce roller tablosuna 1-Admin 2-Kullanıcı eklemelisin)
                };
                _context.Users.Add(user);
                await _context.SaveChangesAsync();
                return RedirectToAction("Login");
            }
            return View(model);
        }
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }
[HttpGet]
public IActionResult Login()
{
    return View();
}
[HttpPost]
public async Task<IActionResult> Login(LoginViewModel model)
{
    if (model == null)
    {
        return BadRequest("Model cannot be null");
    }
    if (ModelState.IsValid)
    {
        var user = await _context.Users.Include(u => u.Role)
                                 .FirstOrDefaultAsync(u => u.Email == model.Email && u.Password == model.Password);
        if (user != null)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email ?? ""),
                new Claim(ClaimTypes.Role, user.Role?.RoleName ?? "User") // Hocanın istediği 'Rol Bazlı Yetkilendirme'nin kalbi burası
            };
            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity));
            if (user.Role?.RoleName == "Admin")
            {
                return RedirectToAction("Index", "Admin"); // Bu sayfayı daha sonra yapacağız
            }
            
            return RedirectToAction("Index", "Home");
        }
        
        ModelState.AddModelError("", "E-posta veya şifre hatalı!");
    }
    return View(model);
}
public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            
            return RedirectToAction("Index", "Home");
        }
    }
}


