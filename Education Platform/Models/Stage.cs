namespace Education_Platform.Models;

public class Stage
{
    public int Id { get; set; }
    public string Name { get; set; }
    public ICollection<Course> Courses { get; set; } = [];
    public ICollection<Teacher> Teachers { get; set; } = [];
    public ICollection<Student> Students { get; set; } = [];
    public ICollection<Exam> Exams { get; set; } = [];
}
