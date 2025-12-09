namespace WW2QuizWebApp.Models
{
    // Represents a quiz question
    public class Question
    {
        public int Id { get; set; }           // Primary key
        public string QuestionText { get; set; }   // The question itself
        public string OptionA { get; set; }        // Answer option A
        public string OptionB { get; set; }        // Answer option B
        public string OptionC { get; set; }        // Answer option C
        public string OptionD { get; set; }        // Answer option D
        public string CorrectOption { get; set; }  // Correct answer (A, B, C, or D)
    }
}
