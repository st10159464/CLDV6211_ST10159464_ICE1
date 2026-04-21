using Microsoft.AspNetCore.Mvc;

namespace MvcMovie.Controllers;

public class HelloWorldController : Controller
{
    public IActionResult Index()
    {
        ViewData["Message"] = "This is the HelloWorld Index action.";
        return View();
    }

    public IActionResult Welcome(string? name, int numTimes = 1)
    {
        ViewData["Message"] = $"Hello {name ?? "MVC Student"}";
        ViewData["NumTimes"] = numTimes;
        return View();
    }
}
