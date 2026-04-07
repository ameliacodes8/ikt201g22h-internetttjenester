using Microsoft.AspNetCore.Mvc;

namespace Calculator.Controllers;

public class CalculatorController : Controller
{
    // GET
    public IActionResult Index()
    {
        return View();
    }
}