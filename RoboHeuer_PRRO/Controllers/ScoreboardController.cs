using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using RoboHeuer_PRRO.Services;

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
            //ViewBag.UserName = _memoryCache.Get("CurrentUser");
            ViewBag.Scoreboard = "Dice";

            var model = await _scoreboardService.GetBoard("Dice","Ascent","Username");
            return View(model);
        }

        public async Task<IActionResult> ShowBoard(string game, string direction, string column)
        {
            Console.WriteLine($"{game},{direction},{column}");
            //ViewBag.UserName = _memoryCache.Get("CurrentUser");
            ViewBag.Scoreboard = "Dice";

            if(game == "Dice")
            {
                Console.WriteLine("--> Scoreboard Controller activated! \n--- --> Game = 'Dice'");
                ViewBag.Scoreboard = "Dice";
                return PartialView("_scoreboardResult", await _scoreboardService.GetBoard(game, direction, column));
            }
            if (game == "Blackjack")
            {
                Console.WriteLine("--> Scoreboard Controller activated! \n--- --> Game = 'Blackjack'");
                ViewBag.Scoreboard = "Blackjack";
                return PartialView("_scoreboardResult", await _scoreboardService.GetBoard(game, direction, column));
            }
            if (game == "Hangman")
            {
                Console.WriteLine("--> Scoreboard Controller activated! \n--- --> Game = 'Hangman'");
                ViewBag.Scoreboard = "Hangman";
                return PartialView("_scoreboardResult", await _scoreboardService.GetBoard(game, direction, column));
            }
            return NoContent();
        }
    }
}
