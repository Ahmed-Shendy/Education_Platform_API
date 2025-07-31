using System.Data;
using System.Numerics;

namespace Education_Platform.Models;

public class Student
{
    public int Id { get; set; } 

    public string? Last_educational_qualification { get; set; }
    public string? Medical_reports { get; set; }
    public string? Phone_Number { get; set; }  
    public bool? IsDisabled { get; set; } = false ; // Indicates if the student has a disability

    // Navigation properties
    public string UserId { get; set; }
    public User User { get; set; }

    public int? ParentId { get; set; }
    public Parent? Parent { get; set; }

    public int? PlanId { get; set; }
    public Plan? Plan { get; set; }

    public int? RoleId { get; set; }
    public Roles? Role { get; set; }

    public int? AcademicYearId { get; set; }
    public AcademicYear? AcademicYear { get; set; }

    public int? StudyLevelId { get; set; }
    public StudyLevel? StudyLevel { get; set; }

    public int? SemesterId { get; set; }
    public Semester? Semester { get; set; }

    public int? StageId { get; set; }
    public Stage? Stage { get; set; }

    // add School_Class
    public int? School_ClassId { get; set; }
    public School_Class? school_Class { get; set; }
    public ICollection<StudentExam> studentExams { get; set; } = new List<StudentExam>();
    public ICollection<StudentAndTeacher> StudentTeachers { get; set; } = new List<StudentAndTeacher>();
    public ICollection<StudentCourse> StudentCourses { get; set; } = new List<StudentCourse>();
    public ICollection<StudentAttendance> studentAttendances { get; set; } = new List<StudentAttendance>();



}
