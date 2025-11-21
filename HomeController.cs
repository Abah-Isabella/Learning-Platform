using Microsoft.AspNetCore.Mvc;
using LearningPlatform.Helpers;
using LearningPlatform.Models;
using System.Diagnostics;

namespace LearningPlatform.Controllers
{
    [AuthorizeUser] // This ensures all actions require login
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            // Get username from session
            var username = HttpContext.Session.GetString("Username");
            ViewBag.Username = username;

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
}