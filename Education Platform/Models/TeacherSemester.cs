namespace Education_Platform.Models;

public class TeacherSemester
{
    public int TeacherId { get; set; }
    public int SemesterId { get; set; }

    public Teacher Teacher { get; set; }
    public Semester Semester { get; set; }
}
