using System.Diagnostics;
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

            bool userExists = await _context.Usertables.AnyAsync
                (u => u.UserName == user.UserName);

            if (userExists)
            {
                return PartialView("~/Views/Home/SameUser.cshtml", user);
            }

            Console.WriteLine("UserAction Add: ------------------------- User NOT exists: " + user.UserName);

            _context.Usertables.Add(user);

            await _context.SaveChangesAsync();

            //getting user id from new user from tabel
            var getTmpUser = _context.Usertables.FirstOrDefault(u => u.UserName == user.UserName);
            Console.WriteLine("UserAction Add: ------------------------- New User id: " + getTmpUser.UserId);


            _myCache.Set("CurrentUser", user.UserName);
            _myCache.Set("CurrentUserId", getTmpUser.UserId);

            Console.WriteLine(_myCache.Get("CurrentUser") + "------------------------ CacheUsername");

<<<<<<< HEAD
            return View("~/Views/Home/Danke.cshtml", _myCache.Get("CurrentUser"));
=======
            return View("~/Views/Home/danke.cshtml", _myCache.Get("CurrentUser"));
>>>>>>> origin/Develop
        }
    }
}
