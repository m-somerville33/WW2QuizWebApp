namespace WW2QuizWebApp.Models
{
    // Represents an answer a user gives to a quiz question
    public class UserAnswer
    {
        public int Id { get; set; }         // Primary key
        public int UserId { get; set; }     // ID of the user
        public int QuestionId { get; set; } // ID of the question
        public string SelectedOption { get; set; } // A, B, C, or D
    }
}
