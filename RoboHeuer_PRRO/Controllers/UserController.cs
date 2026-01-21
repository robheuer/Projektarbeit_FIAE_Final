using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RoboHeuer_PRRO.Data;
using RoboHeuer_PRRO.Interfacess;
using RoboHeuer_PRRO.Models;


namespace RoboHeuer_PRRO.Controllers
{
    public class UserController : Controller
    {
        private readonly AppDbContext _context;
        private IUser _user;
        public UserController(AppDbContext context, IUser user)
        {
            _context = context;
            _user = user;
        }

        public async Task<IActionResult> CheckUserName(string UserName)
        {
            bool isAvailable = !await _context.Usertables.AnyAsync(u => u.UserName == UserName);
            return Json(isAvailable);

        }

        /*

        [HttpPost]
        public async Task<ActionResult<Usertable>> Add(Usertable user)
        {
            if (ModelState.IsValid == false)
            {
                return View(user);

            }
            else
            {
                bool userExists = await _context.Usertables.AnyAsync
                    (u => u.UserName == user.UserName);

                if (userExists)
                {
                    //ModelState.AddModelError("UserName", "Die Benutzer existiert bereits" );
                    return View("~/Views/Home/UserDataSenden.cshtml");//,_user.User = user.UserName );
                }
                else
                {
                    _context.Usertables.Add(user);
                    _user.User = user.UserName;
                    await _context.SaveChangesAsync();

                    return View("~/Views/Home/Index.cshtml", _user.User);
                }
            }
        }

        */

    }
}
