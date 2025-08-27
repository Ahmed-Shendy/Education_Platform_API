namespace Education_Platform.Models;

public class ScheduleDayes
{
    public int Id { get; set; }
    public string DayName { get; set; } // e.g., "Monday", "Tuesday", etc.

    public int AcademicScheduleId { get; set; } // Foreign key to AcademicSchedule

    public AcademicSchedule AcademicSchedule { get; set; } = null!; // Navigation property to AcademicSchedule
    public ICollection<ScheduleTeacherCourse> ScheduleTeacherCourses { get; set; } = []; // Navigation property to related ScheduleTeacherCourses
}
