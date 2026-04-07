using Assignment_3.Data;
using Assignment_3.Models;
using Microsoft.AspNetCore.Mvc;

namespace Assignment_3.Controllers;

public class GuestbookController : Controller
{
    private readonly ApplicationDbContext _db;
    
    public GuestbookController(ApplicationDbContext db)
    {
        _db = db;
    }
    
    public IActionResult Index()
    {
        var entries = _db.GuestbookEntries.ToList();
        return View(entries);
    }

    [HttpGet]
    public IActionResult Add()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Add(GuestbookEntry entry)
    {

        if (!ModelState.IsValid)
        {
            return View(entry);
        }

        _db.GuestbookEntries.Add(entry);
        _db.SaveChanges();

        return Redirect("/Guestbook");
    }
}