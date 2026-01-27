using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using RoboHeuer_PRRO.Data;
using RoboHeuer_PRRO.Interfacess;
using RoboHeuer_PRRO.Models;


namespace RoboHeuer_PRRO.Controllers
{
    public class UserController : Controller
    {
        private readonly AppDbContext _context;
        
        private IUser _user;
        private readonly IMemoryCache _myCache;
        public UserController(AppDbContext context, IUser user, IMemoryCache myCache)
        {            
            _context = context;
            _user = user;
            _myCache = myCache;
        }

        public async Task<IActionResult> CheckUserName(string UserName)
        {
            bool isAvailable = !await _context.Usertables.AnyAsync(u => u.UserName == UserName);
            return Json(isAvailable);

        }

        

        [HttpPost]
        public async Task<ActionResult<Usertable>> Add(Usertable user)
        {
            if (ModelState.IsValid == false)
            {
                return View(user);
            }
            else
            {
                Console.WriteLine(user + " was?");

                bool userExists = await _context.Usertables.AnyAsync
                    (u => u.UserName == user.UserName);
               

                if (userExists)
                {
                    //return View("~/Views/Home/UserDataSenden.cshtml");
                    return PartialView("~/Views/Home/SameUser.cshtml",user);
                }
                else
                {
                    _context.Usertables.Add(user);
                    //_user.User = user.UserName;

                    _myCache.Set("CurrentUser", user.UserName);
                    _context.Usertables.Set("CurrentUserId", _context.Usertables.UserId);

                    Console.WriteLine(_myCache.Get("CurrentUser") + "------------------------ CacheUsername");
                    Console.WriteLine(_myCache.Get("CurrentUserId") + "------------------------ CurrentUserId");

                    await _context.SaveChangesAsync();

                    return View("~/Views/Home/Index.cshtml", _myCache.Get("CurrentUser"));
                }
            }
        }

        

    }
}
