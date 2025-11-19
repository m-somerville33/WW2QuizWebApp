using Microsoft.AspNetCore.Mvc;
using WW2QuizWebApp.Data;
using System.Linq;

namespace WW2QuizWebApp.Controllers
{
    public class QuestionsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public QuestionsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var questions = _context.Questions.ToList();
            return View(questions);
        }
    }
}
