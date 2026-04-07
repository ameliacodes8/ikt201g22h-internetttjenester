using System.Diagnostics;
using assignment_4.Data;
using Microsoft.AspNetCore.Mvc;
using assignment_4.Models;
using Microsoft.AspNetCore.Identity;

namespace assignment_4.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _um;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
        _db = _db;
        _um = _um;
    }

    public IActionResult Index()
    {
      //  var user = _um.GetUserAsync(User).Result;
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