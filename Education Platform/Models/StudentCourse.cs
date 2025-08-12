namespace Education_Platform.Models;

public class StudentCourse
{
    public int StudentId { get; set; }
    public int CourseId { get; set; }

    public int? TeacherId { get; set; }
    public Teacher? Teacher { get; set; }
    public bool IsPayed { get; set; } = false;

    public Student Student { get; set; }
    public Course Course { get; set; }
}