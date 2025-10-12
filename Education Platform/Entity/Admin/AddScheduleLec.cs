using Education_Platform.Entity.Parent;
using Education_Platform.Entity.Shared;
using Education_Platform.Models;
using Education_Platform.Services;

namespace Education_Platform.Entity.Admin;

// Add Lec to schedule
public class AddScheduleLec
{
    [Required]
    public int ScheduleDayesId { get; set; }
    //[Required]
    //public string DayName { get; set; }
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
    public int? Capacity { get; set; } // Maximum number of students allowed in the class
    public int courentStudents { get; set; } = 0; // Current number of students in the class
    public string? Stage { get; set; } // Navigation property to Stage entity
  //  public ICollection<SemesterCourses> semesterCourses { get; set; } = new List<SemesterCourses>(); 
    public ICollection<classStudents> classStudents { get; set; } = new List<classStudents>(); 


}


public class classSchedule
{
    public int Id { get; set; } // Schedule ID
    public string Name { get; set; } = string.Empty; // Schedule name, e.g., "Monday Schedule"

    public string? ScheduleTime { get; set; } = string.Empty; // e.g., "Morning", "Afternoon"
    public int? ScheduleTimeId { get; set; }
    public string StudyLevel { get; set; } = string.Empty; // e.g., "Grade 1", "Grade 2"
    public string Semester { get; set; } = string.Empty; // e.g., "Fall 2023", "Spring 2024"

    public ICollection<ScheduleDayesDto> scheduleDayes { get; set; } = new List<ScheduleDayesDto>(); 
}
public class ScheduleDayesDto
{
    public int Id { get; set; } // Primary key for ScheduleDayes
    public string DayName { get; set; } // e.g., "Monday", "Tuesday"

    public ICollection<ScheduleDetails> Lectures { get; set; } = new List<ScheduleDetails>(); // Collection of lectures in the schedule day
}
public class ScheduleDetails
{
    public int Id { get; set; }
    public string? TeacherName { get; set; }
    public int? TeacherId { get; set; }
    public string CourseName { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
    public TimeSpan Duration { get; set; }  // 01:30:00
    public string? LectureLink { get; set; } // Link to the lecture video or resource
    public bool IsActive { get; set; } = false; // Indicates if the schedule is active

}

public class SemesterCourses
{
    public int SemesterId { get; set; }
    public string SemesterName { get; set; }
    public List<classtCourses> Courses { get; set; }
}

public class classtCourses
{

    public int CourseId { get; set; } // Student ID
    public string CourseNameName { get; set; }
    public string TeacherName { get; set; } 
    public int TeacherId { get; set; } 
}

public class classStudents
{
    public int Id { get; set; } // Student ID
    public string Name { get; set; } = string.Empty; // Student name

    public List<string>? ParentPhones { get; set; } = [];
    public string? Plan { get; set; }
}




public class ScheduleDayesTeacherDto
{
  //  public int DayId { get; set; } // Primary key for ScheduleDayes
    public string DayName { get; set; } // e.g., "Monday", "Tuesday"

    public ICollection<ScheduleDetailsTeacher> Lectures { get; set; } = new List<ScheduleDetailsTeacher>(); // Collection of lectures in the schedule day
}
public class ScheduleDetailsTeacher
{
    public int Id { get; set; }

    public string StudyLevel { get; set; }
    public string CourseName { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
    public TimeSpan Duration { get; set; }  // 01:30:00
    public string? LectureLink { get; set; } // Link to the lecture video or resource
    public bool IsActive { get; set; } = false; // Indicates if the schedule is active

}


public class AdminDisplayDto
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Email { get; set; } = null!;
}

// create class AdminDeshboardDto
public class AdminDeshboardDto
{
    public int TotalTeachers { get; set; }
    public List<TotalStudnetInPlanDto> TotalStudentsInPlans { get; set; } = new();
    public List<TotalStudentInCountryDto> TotalStudentsInCountries { get; set; } = new();
    public List<TotalStudentInLevelDto> TotalStudentInLevels { get; set; } = new();
}
public class TotalStudentInLevelDto
{
    public string LevelName { get; set; } = null!;
    public int TotalStudents { get; set; }
}

public class TotalStudnetInPlanDto
{
    public string PlanName { get; set; } = null!;
    public int TotalStudents { get; set; }
}

public class TotalStudentInCountryDto
{
    public string Country { get; set; } = null!;
    public int StudentCount { get; set; }
}

public class DisplayStudentApplyByLevel
{
    public string StudyLevelName { get; set; }
    public List<studentAppliesResult> studentApplies { get; set; } = new List<studentAppliesResult>();
}

public class studentAppliesResult
{

    public int Id { get; set; }
    public string studentName { get; set; }
    public int studentId { get; set; }
    public int planId { get; set; }
    public string planName { get; set; }
    public int? scheduleTimeId { get; set; }
    public string? scheduleTimeName { get; set; }
    public int ParentId { get; set; }
    public string Parent_WhatsApp_number { get; set; }
    public List<string> Parent_Phones { get; set; } = new List<string>();
    public string StudyLevelName { get; set; }
    public decimal TotlePrice { get; set; }

    public DateTime AppliedAt { get; set; } = DateTime.Now;
    public ICollection<StudentApplyCourseDTO>? Courses { get; set; } = new List<StudentApplyCourseDTO>();
}