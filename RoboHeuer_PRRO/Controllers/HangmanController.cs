using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using RoboHeuer_PRRO.Interfacess;
using RoboHeuer_PRRO.Models;

namespace RoboHeuer_PRRO.Controllers
{
    public class HangmanController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IScore _score;
        public HangmanController(ILogger<HomeController> logger, IScore score)
        {
            _logger = logger;
            _score = score;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<ActionResult<ScoreHangman>> PostScore(ScoreHangmanDto ScoreHangman)
        {
            Console.WriteLine("-------------------------------------------------test");
            await _score.PutScore(ScoreHangman);
            return BadRequest();
        }
  
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
