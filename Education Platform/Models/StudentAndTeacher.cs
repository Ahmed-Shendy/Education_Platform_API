namespace Education_Platform.Models;

public class StudentAndTeacher
{
    public int StudentId { get; set; }
    public int TeacherId { get; set; }

    public Student Student { get; set; }
    public Teacher Teacher { get; set; }
}
