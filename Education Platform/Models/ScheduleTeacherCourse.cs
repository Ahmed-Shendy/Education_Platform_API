namespace Education_Platform.Models;

public class ScheduleTeacherCourse
{
    public int Id { get; set; }

    public ScheduleDayes scheduleDayes { get; set; } = null!; // Navigation property to ScheduleDayes
    public int ScheduleDayesId { get; set; } // Foreign key to ScheduleDayes

    public int? TeacherId { get; set; }
    public int CourseId { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
    public TimeSpan Duration { get; set; }  // 01:30:00

    public bool IsActive { get; set; } = false; // Indicates if the schedule is active
    public string? LectureLink { get; set; } // Link to the lecture video or resource

    // Navigation properties
    public Teacher? Teacher { get; set; }
    public Course Course { get; set; }

    public ICollection<StudentAttendance> StudentAttendances { get; set; } = new List<StudentAttendance>();
}

