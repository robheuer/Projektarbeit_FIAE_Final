using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using RoboHeuer_PRRO.Interfacess;
using RoboHeuer_PRRO.Models;
using RoboHeuer_PRRO.Services;
using System.Diagnostics;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace RoboHeuer_PRRO.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ScoreboardService _scoreboardService;
        private readonly IMemoryCache _memoryCache;

        public HomeController(ILogger<HomeController> logger, ScoreboardService scoreboardService, IMemoryCache memoryCache)
        {
            _logger = logger;
            _scoreboardService = scoreboardService;
            _memoryCache = memoryCache;
        }










        public async Task<ActionResult> SortBoard(string scoreboard, string property)
        {
            ViewBag.currentScoreboard = scoreboard;

            if(_memoryCache.Get("ScoreboardList") != null)
            {
                if (property.ToString() == "Username")
                {
                    return PartialView("_scoreboardResult", await _scoreboardService.SortBoards(scoreboard, property));
                }
                else if (property.ToString() == "Win")
                {
                    return PartialView("_scoreboardResult", await _scoreboardService.SortBoards(scoreboard, property));
                }
                else if (property.ToString() == "Lose")
                {
                    return PartialView("_scoreboardResult", await _scoreboardService.SortBoards(scoreboard, property));
                }
                else if (property.ToString() == "Score")
                {
                    return PartialView("_scoreboardResult", await _scoreboardService.SortBoards(scoreboard, property));
                }
                else if (property.ToString() == "Ratio")
                {
                    return PartialView("_scoreboardResult", await _scoreboardService.SortBoards(scoreboard, property));
                }
                else if (property.ToString() == "Main")
                {
                    Console.WriteLine("--------------------------------------------------------------MAIN DAS IST ");
                    return PartialView("_scoreboardResult", await _scoreboardService.SortBoards(scoreboard, "Username"));
                }
                else 
                {
                    Console.WriteLine("------------------------------------------------------------ELSE IST ");
                    return PartialView("_scoreboardResult", _memoryCache.Get("ScoreboardList"));
                }
            }

            ViewBag.UserName = _memoryCache.Get("CurrentUser");
            //_memoryCache.Set("ScoreboardList", await _scoreboardService.GetBoard(scoreboard));
            return PartialView("_scoreboardResult", _memoryCache.Get("ScoreboardList"));     
        }

        public async Task<ActionResult> ShowScoreboard()
        {
            var result = await _scoreboardService.PrintScoreboard();

            return View(result);
            //return RedirectToAction("SortBoard", new {scoreboard = "Dice", property = "Username"});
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
