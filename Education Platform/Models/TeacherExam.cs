namespace Education_Platform.Models;

public class TeacherExam
{
    public int TeacherId { get; set; }
    public int ExamId { get; set; }

    public Teacher Teacher { get; set; }
    public Exam Exam { get; set; }
}

