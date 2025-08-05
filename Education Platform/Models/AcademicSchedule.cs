namespace Education_Platform.Models;

public class AcademicSchedule
{
    public int Id { get; set; }
    public string Name { get; set; }
    public DateOnly Date { get; set; }
    public Semester Semester { get; set; } = null!; // Navigation property to Semester
    public int SemesterId { get; set; } // Foreign key to Semester
    public int? School_ClassId { get; set; } // Foreign key to School_Class
    public School_Class? School_Class { get; set; } = null!; // Navigation property to School_Class 

    public ICollection<ScheduleTeacherCourse> ScheduleTeacherCourses { get; set; } = [];



}

