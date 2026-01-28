using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using RoboHeuer_PRRO.Models;
using RoboHeuer_PRRO.Services;

namespace RoboHeuer_PRRO.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ScoreboardService _scoreboardService;

        public HomeController(ILogger<HomeController> logger, ScoreboardService scoreboardService)
        {
            _logger = logger;
            _scoreboardService = scoreboardService;
        }

        public async Task<ActionResult> ScoreboardOf(string scoreboard)
        {
            var data = await _scoreboardService.GetBoard(scoreboard);

            return PartialView("_scoreboardResult", data);
        }

        public async Task<ActionResult> ShowScoreboard()
        {
            var result = await _scoreboardService.PrintScoreboard();

            return View(result);
        }

        public IActionResult UserDataSenden()
        {
            return View();
        }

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
}
