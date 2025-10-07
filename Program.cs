using Microsoft.EntityFrameworkCore;
using WW2QuizWebApp.Data;
using WW2QuizWebApp.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Add the database context BEFORE building the app
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// Seed a test question only if the database is empty
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

    if (!context.Questions.Any())
    {
        var question = new Question
        {
            QuestionText = "Who was the British Prime Minister during most of WWII?",
            OptionA = "Winston Churchill",
            OptionB = "Neville Chamberlain",
            OptionC = "Clement Attlee",
            OptionD = "Stanley Baldwin",
            CorrectOption = "A"
        };

        context.Questions.Add(question);
        context.SaveChanges();
        Console.WriteLine("Test question added!");
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
