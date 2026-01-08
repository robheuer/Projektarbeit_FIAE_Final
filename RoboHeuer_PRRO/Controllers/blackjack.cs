using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using MySqlConnector;

namespace RoboHeuer_PRRO.Controllers
{
    public class blackjack : Controller
    {
       
            static void Main(string[] args)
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
                int k2 = rnd.Next(1, 53);

                string sql = "SELECT karten_id, wert, bild FROM karten WHERE karten_id IN (@k1, @k2)";
                using var command = new MySqlConnector.MySqlCommand(sql, connection);
                command.Parameters.AddWithValue("@k1", k1);
                command.Parameters.AddWithValue("@k2", k2);

                using var reader = command.ExecuteReader();

                while (reader.Read())
                {
                    int id = reader.GetInt32("karten_id");
                    int wert = reader.GetInt32("wert");
                    string bild = reader.GetString("bild");
                    summe += wert;

                    Console.WriteLine($"{id} | {wert} | {bild}");

                }
                Console.WriteLine(summe);
            }
        }
    }


