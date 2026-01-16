using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RoboHeuer_PRRO.Models;
using RoboHeuer_PRRO.Data;
namespace RoboHeuer_PRRO.Controllers
{
    public class BlackjackController : Controller
    {
        private readonly ILogger<BlackjackController> _logger;
        private readonly AppDbContext _context;
        public BlackjackController(ILogger<BlackjackController> logger, AppDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        [HttpPost]
        public IActionResult ClearList()
        {
            Used_Cards.dk.Clear();

            _logger.LogInformation("List cleared via AJAX");

            //TempData["Hallo"] = "Hallo";

            //return RedirectToAction("Database", "CreateUser");
            // return Action();
            return Ok();
        }

        public async Task<Karten?> getCard(int id)
        {
            return await _context.Kartens.FirstOrDefaultAsync(m => m.KartenId == id);
        }
        [HttpGet]
        public async Task<IActionResult> GetData()
        {
            /*string connectionString =
                "Server=localhost;" +
                "Port=3306;" +
                "Database=karte;" +
                "User=root;" +
                "Password=betalo;";*/

            //using var connection = new MySqlConnector.MySqlConnection(connectionString);
            //connection.Open();
            //_logger.LogInformation($"{connectionString}");
           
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
         
            //int k2 = rnd.Next(1, 53);

           // string sql = "SELECT karten_id, wert, bild FROM karten WHERE karten_id IN (@k1)";
            //using var command = new MySqlConnector.MySqlCommand(sql, connection);
            //command.Parameters.AddWithValue("@k1", k1);
            //command.Parameters.AddWithValue("@k2", k2);

            //using var reader = command.ExecuteReader();
            //int[] ids = new int[2];
            //string[] bilder = new string[2];
            //int i = 0;
            uint id = 0;
            uint wert = 0;
            string bild = "aa";

            var getcard = await getCard(k1);
            
                
                id = getcard.KartenId;
                wert = getcard.Wert;
                bild = getcard.Bild;
                //summe += wert;
                //ids[i] = id;
                //bilder[i] = bild;
                //i++;
                //Console.WriteLine($"{id} | {wert} | {bild}");

            //Console.WriteLine(summe);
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
    }
}


