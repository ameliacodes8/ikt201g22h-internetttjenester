using assignment_4.Data;
using assignment_4.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace assignment_4.Controllers;

public class BlogController : Controller
{
    private ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;

    public BlogController(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
    {
        _db = db;
        _userManager = userManager;
    }
    
    // GET
    [AllowAnonymous]
    public IActionResult Index()
    {
        var posts = _db.BlogPosts.Include(post => post.User).OrderByDescending(post => post.id).ToList();

        return View(posts);
    }
    
    [Authorize]
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        ApplicationUser usr = await GetCurrentUserAsync();
        var post = _db.BlogPosts.Where(post => post.id == id).First();
        if (usr.Id != post.UserId)
        {
            return Redirect("/Blog");
        }
        return View(post);
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Edit(BlogPost entry, int id)
    {
        ApplicationUser usr = await GetCurrentUserAsync();
        var post = _db.BlogPosts.Where(post => post.id == id).First();
        if (usr.Id != post.UserId)
        {
            return Redirect("/Blog");
        }
        post.Content = entry.Content;
        post.Summary = entry.Summary;
        post.Title = entry.Title;
        _db.SaveChanges();
        return Redirect("/Blog");
    }

    [HttpGet]
    [Authorize]
    public IActionResult Add()
    {
        return View();
    }
    
    private Task<ApplicationUser> GetCurrentUserAsync() => _userManager.GetUserAsync(HttpContext.User);
    [HttpPost]
    public async Task<IActionResult> Add(BlogPost entry)
    {
        if (!ModelState.IsValid)
        {
            return View("Add");
        }

        ApplicationUser usr = await GetCurrentUserAsync();
        entry.UserId = usr.Id;
        entry.DateCreated = DateTimeOffset.Now;

        _db.BlogPosts.Add(entry);
        _db.SaveChanges();

        return Redirect("/Blog");
    }
    
}