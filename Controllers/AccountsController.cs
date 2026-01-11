using Microsoft.AspNetCore.Mvc;
using SalaFitness.Data;
using SalaFitness.Models;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace SalaFitness.Controllers
{
    public class AccountsController : Controller
    {
        private readonly AppDbContext _context;

        public AccountsController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(string username, string password)
        {
            var user = _context.Users
                .FirstOrDefault(u => u.Username == username && u.PasswordHash == password);

            if (user != null)
            {

                HttpContext.Session.SetString("Username", user.Username);
                HttpContext.Session.SetString("Role", user.Role);
                return RedirectToAction("Index", "Home");
            }

            ViewBag.Error = "Invalid username or password";
            return View();
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(User user)
        {
            if (ModelState.IsValid)
            {

                _context.Users.Add(user);
                _context.SaveChanges();
                return RedirectToAction("Login");
            }
            return View(user);
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }


        [HttpPost("api/accounts/login")]
        [IgnoreAntiforgeryToken]
        public IActionResult MobileLogin([FromBody] LoginRequest model)
        {

            var user = _context.Users
                .FirstOrDefault(u => u.Username == model.Username && u.PasswordHash == model.Password);

            if (user != null)
            {

                return Ok(new
                {
                    Success = true,
                    Username = user.Username,
                    Role = user.Role
                });
            }

            return Unauthorized(new { Success = false, Message = "Date de logare incorecte." });
        }
    }

    public class LoginRequest
    {
        public string Username { get; set; }
        public string Password { get; set; }
    }
}