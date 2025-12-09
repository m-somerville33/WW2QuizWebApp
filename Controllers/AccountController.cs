using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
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

        // Show login page
        public IActionResult Login()
        {
            return View();
        }

        // Handle login form submission
        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            // Check if the username and password match a user in the database
            var user = _context.Users.FirstOrDefault(u => u.Username == username && u.Password == password);

            if (user != null)
            {
                // Store logged-in user info in session
                HttpContext.Session.SetInt32("UserId", user.Id);
                HttpContext.Session.SetString("Username", user.Username);

                // Redirect to the welcome page of the quiz
                return RedirectToAction("Index", "Home");
            }

            // Show error message if login failed
            ViewBag.Error = "Invalid username or password";
            return View();
        }

        // Log out the user
        public IActionResult Logout()
        {
            HttpContext.Session.Clear(); // remove all session data
            return RedirectToAction("Login");
        }
    }
}
