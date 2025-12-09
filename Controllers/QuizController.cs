using Microsoft.AspNetCore.Mvc;
using WW2QuizWebApp.Data;
using WW2QuizWebApp.Helpers;
using WW2QuizWebApp.Models;

namespace WW2QuizWebApp.Controllers
{
    public class QuizController : Controller
    {
        private readonly ApplicationDbContext _context; // Database context for questions

        public QuizController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Quiz
        public IActionResult Index(int questionNumber = 0)
        {
            // Get all questions from database
            var questions = _context.Questions.ToList();

            if (questions.Count == 0)
                return View("EmptyQuiz"); // Show this view if no questions exist

            // Store info for the view
            ViewBag.QuestionNumber = questionNumber;
            ViewBag.TotalQuestions = questions.Count;

            // Load previous answer from session if it exists
            var userAnswers = HttpContext.Session.GetObjectFromJson<Dictionary<int, string>>("UserAnswers")
                              ?? new Dictionary<int, string>();

            string selectedAnswer = null;
            if (userAnswers.ContainsKey(questions[questionNumber].Id))
                selectedAnswer = userAnswers[questions[questionNumber].Id];

            ViewBag.SelectedAnswer = selectedAnswer;

            // Show the current question
            return View(questions[questionNumber]);
        }

        // POST: /Quiz
        [HttpPost]
        public IActionResult Index(int questionNumber, string selectedAnswer, string action)
        {
            var questions = _context.Questions.ToList();

            // Get answers from session or create new dictionary
            var userAnswers = HttpContext.Session.GetObjectFromJson<Dictionary<int, string>>("UserAnswers")
                              ?? new Dictionary<int, string>();

            // Save current answer if one was selected
            if (!string.IsNullOrEmpty(selectedAnswer))
                userAnswers[questions[questionNumber].Id] = selectedAnswer;

            // Save back to session
            HttpContext.Session.SetObjectAsJson("UserAnswers", userAnswers);

            // Decide which action to take based on the button clicked
            if (action == "Next")
                questionNumber++;
            else if (action == "Previous")
                questionNumber--;
            else if (action == "Submit")
            {
                // Calculate quiz score
                int score = 0;
                var results = new List<QuestionResult>();

                foreach (var q in questions)
                {
                    userAnswers.TryGetValue(q.Id, out string answer);

                    // Increment score if answer is correct
                    if (answer == q.CorrectOption) score++;

                    // Prepare question result to display
                    results.Add(new QuestionResult
                    {
                        QuestionText = q.QuestionText,
                        UserAnswer = answer ?? "No answer",
                        CorrectAnswer = q.CorrectOption,
                        OptionA = q.OptionA,
                        OptionB = q.OptionB,
                        OptionC = q.OptionC,
                        OptionD = q.OptionD
                    });
                }

                var model = new QuizResultViewModel
                {
                    Score = score,
                    Total = questions.Count,
                    QuestionResults = results
                };

                // Clear session after submitting
                HttpContext.Session.Remove("UserAnswers");

                // Show results page
                return View("Results", model);
            }

            // Redirect to next/previous question
            return RedirectToAction("Index", new { questionNumber });
        }
    }
}
