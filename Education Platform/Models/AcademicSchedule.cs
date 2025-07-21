namespace Education_Platform.Models;

public class AcademicSchedule
{
    public int Id { get; set; }
    public string Name { get; set; }
    public DateOnly Date { get; set; }
    public int? SemesterId { get; set; }
    public Semester? Semester { get; set; }
    public int? School_ClassId { get; set; } // Foreign key to School_Class
    public School_Class? School_Class { get; set; } = null!; // Navigation property to School_Class 
    public ICollection<StudentSchedule> StudentSchedules { get; set; } = [];
    public ICollection<ScheduleTeacherCourse> ScheduleTeacherCourses { get; set; } = [];



}
