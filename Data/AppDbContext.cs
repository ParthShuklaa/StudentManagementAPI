//This file will consist of the application's DbContext class which is responsible for interacting with the database
using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
        // this constructor is used to pass the options to the base DbContext class
    }

    //By Defining DBSets like below  we can interact with the corresponding tables in the database
    public DbSet<Student> Students { get; set; } // Represents the students table
    public DbSet<Course> Courses { get; set; } // Represents the courses table
    public DbSet<Enrollment> Enrollments { get; set; } // Represents the enrollments table

    
}
