using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestorantDB.Models;
namespace RestorantDB.Controllers;
public class HomeController : Controller
{
    private readonly RestaurantDbContext _context;
    public HomeController(RestaurantDbContext context)
    {
        _context = context;
    }
    public IActionResult Index()
    {
        return View();
    }
    public async Task<IActionResult> Menu()
    {
        var products = await _context.Products.ToListAsync();
        return View(products);
    }
    public IActionResult About()
     {
         return View();
     }
     public IActionResult Contact()
     {
          return View();
     }
    public IActionResult Privacy()
    {
        return View();
    }
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}


