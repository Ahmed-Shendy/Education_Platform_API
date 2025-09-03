namespace Education_Platform.Models;

public class ScheduleTime
{
    public int Id { get; set; }
    public string Name { get; set; }
    public ICollection<AcademicSchedule>  academicSchedules { get; set; } = [];

    public ICollection<Student> students { get; set; } = [];

}


