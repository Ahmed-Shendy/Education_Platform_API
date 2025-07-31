namespace Education_Platform.Models;

public class StudentAttendance
{
    public int Id { get; set; } // Unique identifier for the attendance record
    public DateTime Date { get; set; } // Date of the attendance record
    public bool IsPresent { get; set; } // Indicates if the student was present or absent
    public int StudentId { get; set; } // Foreign key to Student
    public Student? Student { get; set; } = null!; // Navigation property to Student
    public int scheduleTeacherCourseId { get; set; } // Foreign key to scheduleTeacherCourse
    public ScheduleTeacherCourse? scheduleTeacherCourse { get; set; } = null!; // Navigation property to ScheduleTeacherCourse
}
