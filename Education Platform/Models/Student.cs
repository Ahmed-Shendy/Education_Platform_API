using System.ComponentModel;
using System.Data;
using System.Numerics;

namespace Education_Platform.Models;

public class Student
{
    public int Id { get; set; } 

    public string? Religion { get; set; } 
    public string? Last_educational_qualification { get; set; }
    public string? Medical_reports { get; set; }
    public string? Phone_Number { get; set; }
    [DefaultValue(false)]
    public bool? IsDisabled { get; set; } = false ; // Indicates if the student has a disability

    [DefaultValue(false)]
    public bool IsPayed { get; set; } = false; // Indicates if the student has paid their fees

    public DateTime? ExpiredAt { get; set; } 
    public bool? IsActive { get; set; } // Indicates if the student's account is active

    // Navigation properties
    public string UserId { get; set; }
    public User User { get; set; }

    public int? ParentId { get; set; }
    public Parent? Parent { get; set; }

    public int? PlanId { get; set; }
    public Plan? Plan { get; set; }

    public ScheduleTime? scheduleTime { get; set; } = null!; // Navigation property to ScheduleTime
    public int? ScheduleTimeId { get; set; } // Foreign key to ScheduleTime



    public int StudyLevelId { get; set; }
    public StudyLevel StudyLevel { get; set; }

    public int? SemesterId { get; set; }
    public Semester? Semester { get; set; }

    public int? StageId { get; set; }
    public Stage? Stage { get; set; }

    // add School_Class
    public int? School_ClassId { get; set; }
    public School_Class? school_Class { get; set; }
    public ICollection<StudentCourse> StudentCourses { get; set; } = new List<StudentCourse>();
    public ICollection<StudentAttendance> studentAttendances { get; set; } = new List<StudentAttendance>();

}


public class StudentApply
{
    public int Id { get; set; }
  
    public string studentName { get; set; }
    public int studentId { get; set; }
    public int planId { get; set; }
    public string planName { get; set; }
    public int? scheduleTimeId { get; set; }
    public string? scheduleTimeName { get; set; }

    public int ParentId { get; set; }

    public Parent Parent { get; set; }
    public string StudyLevelName { get; set; }
    public decimal TotlePrice { get; set; }

    public DateTime AppliedAt { get; set; } = DateTime.Now;
    public ICollection<StudentApplyCourse>? Courses { get; set; } = new List<StudentApplyCourse>();

}

public class StudentApplyCourse
{
    public int StudentApplyId { get; set; }
    public StudentApply StudentApply { get; set; }

    public int CourseId { get; set; }
    public string CourseName { get; set; }

}

