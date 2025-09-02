using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.InMemory; // after adding dotnet add package Microsoft.EntityFrameworkCore.InMemory via CLI 

var builder = WebApplication.CreateBuilder(args);
//Adding in memory database
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseInMemoryDatabase("StudentManagementDB"));

//In memory database is configured and is more flexible over connection string as 
// it doesn't require a real database server.

builder.Services.AddControllers();
//Adding Contorllers

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAllOrigins",
        builder => builder.AllowAnyOrigin()
                          .AllowAnyMethod()
                          .AllowAnyHeader());
});



var app = builder.Build();

//seeding data for student
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    if (!db.Courses.Any())
    {
        db.Courses.AddRange(
            new Course { Title = "Mathematics", Description = "Introductory Algebra & Calculus", Credits = 3 },
            new Course { Title = "Computer Science", Description = "Programming Fundamentals", Credits = 4 },
            new Course { Title = "History", Description = "World History and Civilization", Credits = 2 },
            new Course { Title = "Physics", Description = "Mechanics & Thermodynamics", Credits = 3 }
        );

        if (!db.Students.Any())
        {
            db.Students.AddRange(
                new Student { Name = "Alice Johnson", Age = 20, Email = "alice@example.com" },
                new Student { Name = "Bob Smith", Age = 22, Email = "bob@example.com" },
                new Student { Name = "Charlie Brown", Age = 21, Email = "charlie@example.com" }
            );
        }


        db.SaveChanges();
    }
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast = Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast");

//Adding CORS so that Our API can be consumed in an Angular front end for "http://localhost:4200/"running front end
// IServiceCollection serviceCollection = builder.Services.AddCors(options =>
// {
//     options.AddPolicy("AllowAllOrigins",
//         policy =>
//         {
//             policy.WithOrigins("http://localhost:4200/")
//                   .AllowAnyHeader()
//                   .AllowAnyMethod();
//         });

// });
app.UseCors("AllowAllOrigins"); // Allow CORS for all origins

app.MapControllers();//mapping controllers

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
