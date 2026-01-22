using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RoboHeuer_PRRO.Data;
using RoboHeuer_PRRO.Interfacess;
using RoboHeuer_PRRO.Models;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace RoboHeuer_PRRO.Controllers
{
    
    public  class DatabaseController : Controller
    {
        private  readonly AppDbContext _context;
        private readonly IUser _user;

        public  DatabaseController(AppDbContext context, IUser user)
        {
            _user = user;
            _context = context;
        }
        [HttpPost]
        public async Task<IActionResult> DiceScoreToDatabase2([FromBody] ScoreDiceDto json)
        {
            var data = new ScoreDice { Win = json.Win, Lose = json.Lose};

            _context.ScoreDices.Add(data);
            await _context.SaveChangesAsync();

            return Ok(data);
        }







        public async Task<IActionResult> Index()
        {
            var data = await _context.Usertables.ToListAsync();
            return View(data);
        }
        // ENDPOINT Danke nachdem Formular abgeschickt wurde
        public IActionResult Danke()
        {
            var model = new UserViewModel
            {
                user_name = TempData["Name"]?.ToString(),
                email = TempData["Email"]?.ToString()
            };

            return View("~/Views/Home/Danke.cshtml",model);
        }

        // Schreibe Daten in die 'User Tablle'
        // und Springe auf die View 'Danke' im Views/Home Ordner
        [HttpPost]
        public async Task<IActionResult> InsertToUserTable(Usertable data)
        {
            if (ModelState.IsValid)
            {
                TempData["name"] = data.UserName;

                _context.Usertables.Add(data);
                await _context.SaveChangesAsync();
                //return RedirectToAction(nameof(Index));
                return RedirectToAction(nameof(Danke));
            }
            return new NoContentResult();
        }

        // Schreibe Daten in die 'BlackJack Tabelle'
       

        

    }
}
