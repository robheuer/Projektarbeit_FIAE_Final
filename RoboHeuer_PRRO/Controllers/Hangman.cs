using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using RoboHeuer_PRRO.Models;
using Microsoft.Data.Sqlite;
using Microsoft.AspNetCore.Http.HttpResults;
using SQLitePCL;
using System.Threading.Tasks;
using System.Text.Json.Nodes;

namespace RoboHeuer_PRRO.Controllers
{
    public class HangmanController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly TestService _testService;

        public HangmanController(ILogger<HomeController> logger, TestService testService)
        {
            _logger = logger;
            _testService = testService;
        }

        public IActionResult Index()
        {
            Console.WriteLine("Hangman Index");
            return View();
        }
        public async Task<IActionResult> GetUser()
        {
            return View();
        }
        [HttpPost]
        public void BeforeLeave([FromBody] HangmanScoreModel dto)
        {
            Console.WriteLine(dto.Value);
        }
        public void TestService(){
            _testService.HelloWorld();
        }


        /*
        public IActionResult GetHangmanScoreboard()
        {
            List<string> result = new List<string>();
            using (var connection = new SqliteConnection("Data Source=Scoreboard.db"))
            {
                connection.Open();


                // command.CommandText = "INSERT OR IGNORE INTO Transaktionen (date, category, prise, isIncom, description, transactionRaw, metode, inputfilename) " +
                //                       $"VALUES ('{transaktionToAdd.Date}', '{transaktionToAdd.Cat}', '{transaktionToAdd.Value}', '{transaktionToAdd.IsIncomm}'," +
                //                               $"'{transaktionToAdd.DescriptionDestenyRaw}', '{transaktionToAdd.TransactionRaw}'," + 
                //                               $"'{transaktionToAdd.Metode}', 'Konto_1402398919-Auszug_2025_0009.PDF')";


                using (var command = connection.CreateCommand())
                {
                    _logger.LogInformation("------------------------------GetHangmanScoreboard - done------------------------------");
                    command.CommandText = "SELECT * FROM hangman";

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var id = reader.GetInt32(0);

                            var username = reader.GetString(reader.GetOrdinal("username"));

                            result.Add($"id={id}, username={username}");
                        }
                    }
                }
            }


            return Json(result);
        }
        */

        /*
        [HttpPost]
        public IActionResult InsertDataToHangman([FromBody] HangmanDto model)
        {
            if(model == null)
            {
                _logger.LogInformation("model ist null");
                return BadRequest("model ist null");
            }
            if (!ModelState.IsValid)
            {
                _logger.LogInformation($"{ModelState}");
                return BadRequest(ModelState);
            }

            
            _logger.LogInformation($"{model.Username} {model.TotalScore} {model.LongestWord}");

            // using (var connection = new SqliteConnection("Data Source=Scoreboard.db"))
            // {
            //     connection.Open();
            //     SqliteCommand command = connection.CreateCommand();
                
            //     // INSERT INTO "main"."hangman"("id","username","totalscore","longestword") VALUES (4,'',0,0);
                
            //     command.CommandText = "INSERT INTO hangman (username, totalscore, longestword)" + 
            //                             "VALUES ('Donald Trump', -10000, 0)";
            //     _logger.LogInformation("------------------inserted---------------------" + command.ExecuteNonQuery());
            // }

            return Ok();
        }*/

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}