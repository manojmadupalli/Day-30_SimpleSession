using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SimpleSession.Models;

namespace SimpleSession.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        // get the current visit count from session
        var visitCount = HttpContext.Session.GetInt32("VisitCount") ?? 0;
        // using ?? to provide a default value this operator is called null-coalescing operator
        visitCount++; // increase the count by 1
        HttpContext.Session.SetInt32("VisitCount", visitCount); // storing the new count to the session
        // passing the count to the view
        return View(visitCount);

        // if we dont want to pass the count to the view, we can simply return the view without any model
        // using inbuilt key value pair variables are viewdata and viewbag
        // both viewdata and viewbag can be used to pass data from controller to view
        // viewdata is a dictionary object
        //ViewData["VisitCount"] = visitCount;
        // viewbag is a dynamic object
        //ViewBag.VisitCount = visitCount;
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

    public IActionResult Reset() // resetting the session
    {
        //HttpContext.Session.Clear(); // Clear all session data
        HttpContext.Session.Remove("VisitCount"); // Remove specific session variable
        
        return RedirectToAction("Index"); // Redirect to Index action
        //We have other ways also to redirect/ transfer server session server.transfer()
    }
}
