//using Microsoft.AspNetCore.Mvc;
//using System.Net;
//using System.Net.Mail;
//using System.IO;
//using Microsoft.Extensions.Configuration;
//using Microsoft.EntityFrameworkCore.Metadata.Internal;
//using Microsoft.Extensions.Caching.Memory;


//namespace RoboHeuer_PRRO.Controllers
//{
//    public class EmailRequest
//    {
//        public string Email { get; set; }
//        public string Username { get; set; }
//    }
//    public class EmailController : Controller
//    {
//        private readonly IConfiguration _config;
//        private readonly IMemoryCache _memoryCache;

        

//        public EmailController(IConfiguration config, IMemoryCache cache)
//        {
//            _config = config; // injet the appsettings.json
//            _memoryCache = cache;

//        }
//        /*
//        [HttpPost]
//        public void SentEMail([FromBody] EmailRequest request)
//        {
//            var email = _memoryCache.Get("CurrentUserEmail");
//            var username = _memoryCache.Get("CurrentUser");

//            Console.WriteLine("EMAILservice:-----------------------------------------" + email + " " + username);
            
//            try
//            {
//                //path to the file
//                var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "EmailTemplates", "Intro.txt");

//                //read the file

//                var fileData = System.IO.File.ReadAllText(path);

//                fileData = fileData.Replace("{Username}", username);

//                // send the email :

//                new SmtpClient("smtp.gmail.com", 587)
//                {
//                    EnableSsl = true,
//                    UseDefaultCredentials = false,
//                    Credentials = new NetworkCredential(
//                        _config["Email:User"],
//                        _config["Email:Password"]
//                        )
//                }.Send(new MailMessage(
//                    _config["Email:User"],
//                    email,
//                    "Wilkommen!",
//                    fileData
//                    ));

//            }
//            catch (Exception ex)
//            {
//                System.Diagnostics.Debug.WriteLine(ex.Message);
//                throw;
//            }
            

//        }*/

//    }
//}
