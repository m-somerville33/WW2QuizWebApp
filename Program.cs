using Microsoft.EntityFrameworkCore;
using WW2QuizWebApp.Data;
using WW2QuizWebApp.Models;

var builder = WebApplication.CreateBuilder(args);

// Add MVC support (Controllers + Views)
builder.Services.AddControllersWithViews();

// Add session support to store user data between requests
builder.Services.AddSession();

// Set up database connection (SQLite)
builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection"));
});

var app = builder.Build();

// Seed default user and quiz questions
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

    // Ensure database tables exist
    db.Database.EnsureCreated();

    // Add default user if none exist
    if (!db.Users.Any())
    {
        db.Users.Add(new User
        {
            Username = "Mason",
            Password = "1234"
        });
        db.SaveChanges();
    }

    // Seed quiz questions if none exist
    if (!db.Questions.Any())
    {
        db.Questions.AddRange(
            new Question
            {
                QuestionText = "Who was the British Prime Minister during most of WWII?",
                OptionA = "Winston Churchill",
                OptionB = "Neville Chamberlain",
                OptionC = "Clement Attlee",
                OptionD = "Stanley Baldwin",
                CorrectOption = "A"
            },
            new Question
            {
                QuestionText = "Which event started WWII?",
                OptionA = "Attack on Pearl Harbor",
                OptionB = "Invasion of Poland",
                OptionC = "Battle of Britain",
                OptionD = "D-Day",
                CorrectOption = "B"
            },
            new Question
            {
                QuestionText = "Which country was not part of the Axis powers?",
                OptionA = "Germany",
                OptionB = "Italy",
                OptionC = "Japan",
                OptionD = "Soviet Union",
                CorrectOption = "D"
            },
            new Question
            {
                QuestionText = "What year did WWII end?",
                OptionA = "1944",
                OptionB = "1945",
                OptionC = "1946",
                OptionD = "1947",
                CorrectOption = "B"
            },
            new Question
            {
                QuestionText = "What was the largest amphibious invasion in history?",
                OptionA = "Operation Market Garden",
                OptionB = "D-Day",
                OptionC = "Battle of the Bulge",
                OptionD = "Battle of Midway",
                CorrectOption = "B"
            }
        );
        db.SaveChanges();
    }
}

// Error handling and security
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// Middleware
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthorization();

// Default route: go to Home page first
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
);

app.Run();
