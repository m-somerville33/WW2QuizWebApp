using Microsoft.AspNetCore.Mvc;
using WW2QuizWebApp.Data;
using WW2QuizWebApp.Models;
using System.Linq;

namespace WW2QuizWebApp.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            var user = _context.Users
                .FirstOrDefault(u => u.Username == username && u.Password == password);

            if (user != null)
            {
                // Store logged-in user ID in session
                HttpContext.Session.SetInt32("UserId", user.Id);
                return RedirectToAction("Index", "Questions");
            }

            ViewBag.Error = "Invalid username or password";
            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Remove("UserId");
            return RedirectToAction("Login");
        }
    }
}
