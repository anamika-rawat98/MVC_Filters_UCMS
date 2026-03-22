using Microsoft.AspNetCore.Mvc;

namespace Assignment_3.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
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
        // GlobalExceptionFilter redirects here and puts the friendly message in TempData.
        return View();
    }
}
