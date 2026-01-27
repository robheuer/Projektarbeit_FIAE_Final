using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using RoboHeuer_PRRO.Models;

namespace RoboHeuer_PRRO.Controllers
{
    public class HangmanController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        public HangmanController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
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
