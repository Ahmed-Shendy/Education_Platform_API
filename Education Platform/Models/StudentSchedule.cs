namespace Education_Platform.Models;

public class StudentSchedule
{
    public int StudentId { get; set; }
    public int ScheduleId { get; set; }

    public Student Student { get; set; }
    public AcademicSchedule Schedule { get; set; }
}
