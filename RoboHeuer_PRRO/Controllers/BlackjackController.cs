using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RoboHeuer_PRRO.Models;
using RoboHeuer_PRRO.Data;
using RoboHeuer_PRRO.Interfacess;
namespace RoboHeuer_PRRO.Controllers
{
    public class BlackjackController : Controller
    {
        private readonly ILogger<BlackjackController> _logger;
        private readonly AppDbContext _context;
        private readonly IScore _score;
        public BlackjackController(ILogger<BlackjackController> logger, AppDbContext context, IScore score)
        {
            _logger = logger;
            _context = context;
            _score = score;
        }

        [HttpPost]
        public IActionResult ClearList()
        {
            Used_Cards.dk.Clear();

            _logger.LogInformation("List cleared via AJAX");

            return Ok();
        }

        public async Task<Karten?> getCard(int id)
        {
            return await _context.Kartens.FirstOrDefaultAsync(m => m.KartenId == id);
        }
        [HttpGet]
        public async Task<IActionResult> GetData()
        {
            bool check = true;
            int k1 = 0;
            bool random = true;
            Random rnd = new Random();

            while (random)
            {
                while (check)
                {
                    k1 = rnd.Next(1, 53);
                    if (Used_Cards.dk.Contains(k1))
                    {
                        continue;
                    }
                    else
                    {
                        check = false;
                    }
                }
                Used_Cards.dk.Add(k1);  
                random = false;
            }
         
            uint id = 0;
            uint wert = 0;
            string bild = "aa";

            var getcard = await getCard(k1);

            id = getcard.KartenId;
            wert = getcard.Wert;
            bild = getcard.Bild;
               
             List<object> liste= new List<object> {id , wert, Url.Content(bild) };
            
            _logger.LogInformation(
                $"{string.Join(",",Used_Cards.dk)}",
                    Request.Path
                    );
            return Json(liste);
        }
        public IActionResult blackjack() { 
            return View();
        }

        [HttpPost]
        public async Task<ActionResult<ScoreBlackjack>> PostScore([FromBody] ScoreBlackjackDto scoreBlackjack)
        {
            Console.WriteLine("BlackjackController: ------------------------------------------------- " + scoreBlackjack.Win );
            await _score.PutScore(scoreBlackjack);
            return BadRequest();
        }
    }
}


/////////////////////////////////////////////////////