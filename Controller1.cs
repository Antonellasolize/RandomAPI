using Microsoft.AspNetCore.Mvc;

namespace RandomNumberAPI;

public class Controller1 : Controller
{
    // GET
    public IActionResult Index()
    {
        return View();
    }
}