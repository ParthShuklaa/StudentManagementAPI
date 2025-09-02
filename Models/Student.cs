// here is the model class we use to represent a student
public class Student
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public int Age { get; set; }
    public string? Email { get; set; }
    // here we can define ICollection type for Enrollment so that we can hold 
    // all the courses a student is enrolled in
    public ICollection<Enrollment>? Enrollments { get; set; }
}