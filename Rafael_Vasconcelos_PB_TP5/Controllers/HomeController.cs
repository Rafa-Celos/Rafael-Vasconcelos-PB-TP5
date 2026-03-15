using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Rafael_Vasconcelos_PB_TP5.Models;

namespace Rafael_Vasconcelos_PB_TP5.Controllers;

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
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}