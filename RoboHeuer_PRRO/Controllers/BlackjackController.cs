using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using MySqlConnector;

namespace RoboHeuer_PRRO.Controllers
{
    public class BlackjackController : Controller
    {

        [HttpGet]
        public IActionResult GetData()
        {
            string connectionString =
                "Server=localhost;" +
                "Port=3306;" +
                "Database=karte;" +
                "User=root;" +
                "Password=betalo;";


            int summe = 0;
            using var connection = new MySqlConnector.MySqlConnection(connectionString);
            connection.Open();

            Random rnd = new Random();
            int k1 = rnd.Next(1, 53);
            //int k2 = rnd.Next(1, 53);

            string sql = "SELECT karten_id, wert, bild FROM karten WHERE karten_id IN (@k1)";
            using var command = new MySqlConnector.MySqlCommand(sql, connection);
            command.Parameters.AddWithValue("@k1", k1);
            //command.Parameters.AddWithValue("@k2", k2);

            using var reader = command.ExecuteReader();
            //int[] ids = new int[2];
            //string[] bilder = new string[2];
            //int i = 0;
            int id = 0;
            int wert = 0;
            string bild = "aa";
            while (reader.Read())
            {
                
                id = reader.GetInt32("karten_id");
                wert = reader.GetInt32("wert");
                bild = reader.GetString("bild");
                //summe += wert;
                //ids[i] = id;
                //bilder[i] = bild;
                //i++;
                //Console.WriteLine($"{id} | {wert} | {bild}");

            }
            //Console.WriteLine(summe);
             List<object> liste= new List<object> {id , wert, Url.Content(bild) };

            return Json(liste);
        }
        public IActionResult blackjack() { 
            return View();
        }
    }
}


