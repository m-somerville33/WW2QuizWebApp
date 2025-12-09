namespace WW2QuizWebApp.Models
{
    // Represents the the total score and results of the quiz
    public class QuizResultViewModel
    {
        public int Score { get; set; }
        public int Total { get; set; }
        public List<QuestionResult> QuestionResults { get; set; }
    }
}
