namespace WW2QuizWebApp.Models
{
    // Represents a user in the quiz app
    public class User
    {
        public int Id { get; set; }             // Primary key
        public string Username { get; set; }    // User's login name
        public string Password { get; set; }    // User's password
    }
}
