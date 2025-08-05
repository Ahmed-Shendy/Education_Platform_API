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


public class StudentProfile
{
 //   public int Id { get; set; }

    public string? Last_educational_qualification { get; set; }
    public string? Medical_reports { get; set; }
    public string? Photo { get; set; }
    public string? Phone_Number { get; set; }
    public bool? IsDisabled { get; set; }

    // Navigation properties
    public string Email { get; set; }
    public string Password { get; set; }
    public string FullName { get; set; }

    public DateOnly BirthDate { get; set; }
    public string SSN { get; set; } // Social Security Number
    public string? Country { get; set; }
    public string? Governorate { get; set; }
    public string? Gender { get; set; }

    public int? ParentId { get; set; }
    public string? ParentName { get; set; }

    public string? Plan { get; set; }

    public string? StudyLevel { get; set; }

    public string? Stage { get; set; }

    // add School_Class
    public int? School_ClassId { get; set; }
    public string? school_Class { get; set; }
    public ICollection<AllStudentExam> allStudentExams { get; set; } = [];


    
    // public ICollection<StudentCourse> StudentCourses { get; set; } = new List<StudentCourse>();
    // public ICollection<StudentAttendance> studentAttendances { get; set; } = new List<StudentAttendance>();


}

public class  AllStudentExam
{
    public double Grade { get; set; }
    public int Id { get; set; }
    public string Title { get; set; }
    public double Max_Grade { get; set; }  // 100
    public double Min_Grade { get; set; }  // 50 to success
    public DateOnly Date { get; set; } // Date of the exam
    public string StudyLevel { get; set; }

    public string Semester { get; set; }


}

//public class Student_Schedule
//{
//    public string TeacherName { get; set; }
//    public string Course { get; set; }
//    public TimeOnly StartTime { get; set; }
//    public TimeOnly EndTime { get; set; }
//    public TimeSpan Duration { get; set; }  // 01:30:00
//    public DateOnly Date { get; set; }

//    // Navigation properties
//    public AcademicSchedule Schedule { get; set; }
//}