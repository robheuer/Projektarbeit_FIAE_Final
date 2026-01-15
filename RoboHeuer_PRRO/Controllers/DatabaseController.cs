using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RoboHeuer_PRRO.Models;

namespace RoboHeuer_PRRO.Controllers
{
    public class DatabaseController : Controller
    {
        private readonly AppDbContext _context;

        public DatabaseController(AppDbContext context)
        {
            _context = context;
        }
        
        public async Task<IActionResult> Index()
        {
            var data = await _context.UserTable.ToListAsync();
            return View(data);
        }
        // ENDPOINT Danke nachdem Formular abgeschickt wurde
        public IActionResult Danke()
        {
            var model = new UserViewModel
            {
                Name = TempData["Name"]?.ToString(),
                Email = TempData["Email"]?.ToString()
            };

            return View("~/Views/Home/Danke.cshtml",model);
        }

        // Schreibe Daten in die 'User Tablle'
        // und Springe auf die View 'Danke' im Views/Home Ordner
        [HttpPost]
        public async Task<IActionResult> InsertToUserTable(UserViewModel data)
        {
            if (ModelState.IsValid)
            {
                TempData["name"] = data.Name;

                _context.UserTable.Add(data);
                await _context.SaveChangesAsync();
                //return RedirectToAction(nameof(Index));
                return RedirectToAction(nameof(Danke));
            }
            return new NoContentResult();
        }

        // Schreibe Daten in die 'BlackJack Tabelle'
        public async Task<IActionResult> InsertToBlackJackTable(BlackJackViewModel data)
        {
            if (ModelState.IsValid)
            {
                _context.Score_BlackJack.Add(data);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(data);
        }

        /*public async Task<CardViewModel> getCard(int id)
        {
            var card = await _context.Karten.FirstOrDefaultAsync(m => m.KartenId == id);

            return View(card);
        }*/

    }
}
