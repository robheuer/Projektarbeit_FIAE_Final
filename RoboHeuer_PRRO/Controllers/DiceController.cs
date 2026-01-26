using Microsoft.AspNetCore.Mvc;

namespace RoboHeuer_PRRO.Controllers
{
    public class Dice : Controller
    {
        public IActionResult DiceRol()
        {
            return View();
        }
    }
}