using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using RoboHeuer_PRRO.Data;
using RoboHeuer_PRRO.Interfacess;
using RoboHeuer_PRRO.Models;
using System.Diagnostics;
using static Org.BouncyCastle.Math.EC.ECCurve;

using System.Net;
using System.Net.Mail;
using System.IO;
using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore.Metadata.Internal;


namespace RoboHeuer_PRRO.Controllers
{
    public class UserController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _config;


        private IUser _user;
        private readonly IMemoryCache _myCache;
        public UserController(IConfiguration config, AppDbContext context, IUser user, IMemoryCache myCache)
        {            
            _context = context;
            _user = user;
            _myCache = myCache;
            _config = config; // injet the appsettings.json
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
            _myCache.Set("CurrentUserEmail", user.Email);
            _myCache.Set("CurrentUserId", getTmpUser.UserId);

            Console.WriteLine(_myCache.Get("CurrentUser") + "------------------------ CacheUsername");

            /*
            var emptyUser4Dice = new ScoreDice() { UserName =  _myCache.Get("CurrentUser").ToString(), Win = 0, Lose = 0, TotalUserscore = 0};
            _context.ScoreDices.Add(emptyUser4Dice);
            await _context.SaveChangesAsync();
            var emptyUser4Blackjack = new ScoreBlackjack() { UserName = _myCache.Get("CurrentUser").ToString(), Win = 0, Lose = 0 };
            _context.ScoreBlackjacks.Add(emptyUser4Blackjack);
            await _context.SaveChangesAsync();
            var emptyUser4Hangman = new ScoreHangman() { UserName = _myCache.Get("CurrentUser").ToString(), Win = 0, Lose = 0 };
            _context.ScoreHangmen.Add(emptyUser4Hangman);
            await _context.SaveChangesAsync();
            */

            SentEMailTest();


            return View("~/Views/Home/danke.cshtml", _myCache.Get("CurrentUser"));
        }

        public void SentEMailTest()
        {
            var email = _myCache.Get("CurrentUserEmail")?.ToString();
            var username = _myCache.Get("CurrentUser")?.ToString();

            if (email == null)
                return;

            Console.WriteLine("EMAILservice:-----------------------------------------" + email + " " + username);
            
            try
            {
                //path to the file
                var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "EmailTemplates", "Intro.txt");

                //read the file

                var fileData = System.IO.File.ReadAllText(path);

                fileData = fileData.Replace("{Username}", username);

                // send the email :

                new SmtpClient("smtp.gmail.com", 587)
                {
                    EnableSsl = true,
                    UseDefaultCredentials = false,
                    Credentials = new NetworkCredential(
                        _config["Email:User"],
                        _config["Email:Password"]
                        )
                }.Send(new MailMessage(
                    _config["Email:User"],
                    email,
                    "Wilkommen!",
                    fileData
                    ));

            }
            catch (SmtpException ex)
            {
                //    System.Diagnostics.Debug.WriteLine(ex.Message);
                //    throw;
                Console.WriteLine("EMAIL:------------------------------------------------------- not sent.");
            }
            

        }
    }
}
