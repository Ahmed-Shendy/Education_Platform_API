using Education_Platform.Entity.Shared;
using Education_Platform.Models;

namespace Education_Platform.Entity.Admin;

// Add Lec to schedule
public class AddScheduleLec
{
    [Required]
    public int ScheduleId { get; set; }
    [Required]
    public int TeacherId { get; set; }
    [Required]
    public int CourseId { get; set; }
    [Required]
    public TimeOnly StartTime { get; set; }
    [Required]
    public TimeOnly EndTime { get; set; }
}


public class SchoolClassDetails
{
    public int Id { get; set; } // Class ID
    public string Name { get; set; } = string.Empty; // Class name, e.g., "Class 1A"
    public int Capacity { get; set; } // Maximum number of students allowed in the class
    public int courentStudents { get; set; } = 0; // Current number of students in the class
    public string? Stage { get; set; } // Navigation property to Stage entity
    public ICollection<classteachers> classteachers { get; set; } = []; 
    public ICollection<classStudents> classStudents { get; set; } = []; 


}


public class classSchedule
{
    public int Id { get; set; } // Schedule ID
    public string Name { get; set; } = string.Empty; // Schedule name, e.g., "Monday Schedule"
    public DateOnly? Date { get; set; } // Date of the schedule
    public ICollection<ScheduleDetails> Lectures { get; set; } = []; // Collection of lectures in the schedule
}
public class ScheduleDetails
{
    public int Id { get; set; }
    public string TeacherName { get; set; }
    public string CourseName { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
    public TimeSpan Duration { get; set; }  // 01:30:00
}
public class classteachers
{
    public int Id { get; set; } // Student ID
    public string Name { get; set; } = string.Empty; // Student name
}

public class classStudents
{
    public int Id { get; set; } // Student ID
    public string Name { get; set; } = string.Empty; // Student name
}



