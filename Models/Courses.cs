//Course model class
public class Course
{
    public int Id { get; set; }
    public string? Title { get; set; }
    public string? Description { get; set; }
    public int Credits { get; set; }
    public ICollection<Enrollment>? Enrollments { get; set; }
    // here we can define ICollection type for Enrollment so that we can hold 
    // all the students enrolled in a course
}
