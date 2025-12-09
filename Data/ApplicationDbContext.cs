using Microsoft.EntityFrameworkCore;
using WW2QuizWebApp.Models;

namespace WW2QuizWebApp.Data
{
    // This class represents the database and the tables in it
    // Using Entity Framework Core
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Tables in the database
        public DbSet<User> Users { get; set; }
        public DbSet<Question> Questions { get; set; }
        public DbSet<UserAnswer> UserAnswers { get; set; }
    }
}
