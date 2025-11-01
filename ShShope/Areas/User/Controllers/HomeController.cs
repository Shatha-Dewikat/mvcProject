using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ShShope.Data;
using ShShope.Models;

namespace ShShope.User.Controllers
{
    [Area("User")]
    public class HomeController : Controller
    {

        private readonly ILogger<HomeController> _logger;
        ApplicationDbcontext _Context = new ApplicationDbcontext();
        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
           // var cats = _Context.Categories.ToList();
            ViewData["categories"] = _Context.Categories.ToList();
            return View("Index");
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
