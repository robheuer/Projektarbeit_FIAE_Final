using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using MySqlX.XDevAPI.Common;
using RoboHeuer_PRRO.Models;
using RoboHeuer_PRRO.Services;
using System.Threading.Tasks;

namespace RoboHeuer_PRRO.Controllers
{
    public class ScoreboardController : Controller
    {
        private readonly ScoreboardService _scoreboardService;
        private readonly IMemoryCache _memoryCache;
        public ScoreboardController(ScoreboardService scoreboardService, IMemoryCache memoryCache)
        {
            _scoreboardService = scoreboardService;
            _memoryCache = memoryCache;
        }

        public async Task<IActionResult> Board()
        {
            return View();
        }


        public async Task<IActionResult> ShowBoard(string game)
        {
            ViewBag.UserName = _memoryCache.Get("CurrentUser");
            ViewBag.Scoreboard = "Dice";

            if(game == "Dice")
            {
                Console.WriteLine("--> Scoreboard Controller activated! \n--- --> Game = 'Dice'");
                ViewBag.Scoreboard = "Dice";
                return PartialView("_scoreboardResult", await _scoreboardService.GetBoard(game));
            }
            if (game == "Blackjack")
            {
                Console.WriteLine("--> Scoreboard Controller activated! \n--- --> Game = 'Blackjack'");
                ViewBag.Scoreboard = "Blackjack";
                return PartialView("_scoreboardResult", await _scoreboardService.GetBoard(game));
            }
            if (game == "Hangman")
            {
                Console.WriteLine("--> Scoreboard Controller activated! \n--- --> Game = 'Hangman'");
                ViewBag.Scoreboard = "Hangman";
                return PartialView("_scoreboardResult", await _scoreboardService.GetBoard(game));
            }




            return NoContent();

        }
    }
}
