//This is a controller class for student management, we dont need and Views as i is a API Project 
using Microsoft.AspNetCore.Mvc; // for ApiController and ControllerBase

[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase //base class for API controllers is providing default behavior
{
    private readonly AppDbContext _context;

    public StudentsController(AppDbContext context)
    {
        _context = context;
    }
    //we will define it URL 
    [HttpGet] //GET api/students
    public IActionResult GetAllStudents() // returning all students
    {
        var students = _context.Students.ToList();
        return Ok(students);
    }

    public IActionResult GetStudentById(int id) // returning a student by id
    {
        var student = _context.Students.Find(id);
        if (student == null)
        {
            return NotFound();
        }
        return Ok(student);
    }

    public IActionResult CreateStudent(Student student) // creating a new student
    {
        _context.Students.Add(student);
        _context.SaveChanges();
        return CreatedAtAction(nameof(GetStudentById), new { id = student.Id }, student);
    }

    // Add your action methods here
}
