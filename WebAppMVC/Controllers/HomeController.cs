using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using WebAppMVC.Models;

namespace WebAppMVC.Controllers;

public class HomeController : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        return View(new StudentInputModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Index(StudentInputModel input)
    {
        if (!ModelState.IsValid)
        {
            return View(input);
        }

        var displayModel = new StudentDisplayModel
        {
            Course = input.Course
        };

        return View("Display", displayModel);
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