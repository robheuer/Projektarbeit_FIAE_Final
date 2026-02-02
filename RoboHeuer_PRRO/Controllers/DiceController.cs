using Microsoft.AspNetCore.Mvc;
using RoboHeuer_PRRO.Models;
using RoboHeuer_PRRO.Data;
using RoboHeuer_PRRO.Interfacess;

namespace RoboHeuer_PRRO.Controllers
{
    public class DiceController : Controller
    {
        private readonly ILogger<DiceController> _logger;
        private readonly IScore _score;
        public DiceController(ILogger<DiceController> logger, IScore score)
        {
            _logger = logger;
            _score = score;
        }
        public IActionResult DiceRol()
        {
            return View();
        }

        [HttpPost]
        public async Task<ActionResult<ScoreDice>> PostScore([FromBody] ScoreDiceDto scoreDice)
        {
            Console.WriteLine("DiceController: ------------------------------------------------- " + scoreDice.Win);
            await _score.PutScore(scoreDice);
            return BadRequest();
        }
    }
}