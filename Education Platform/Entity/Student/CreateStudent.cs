using Education_Platform.Settings;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using ValidationResult = FluentValidation.Results.ValidationResult;
namespace Education_Platform.Entity.Student;

public class CreateStudent
{
    [Required]
    public string FirstName { get; set; }
    public DateOnly BirthDate { get; set; }

   // public string? Religion { get; set; }


    [Required]
    public int StageId { get; set; }
    [Required]
    public int StudyLevelId { get; set; }

    [Required]
    public int semesterId { get; set; } = 1; // The semester in which the student is being enrolled
    [Required]
    public int ParentId { get; set; }

    public string Gender { get; set; }
    [Required]
    public string Country { get; set; }
    public string? Phone_Number { get; set; }
    public IFormFile? Last_educational_qualifications { get; set; }
    [Required]
    public IFormFile PhotoPath { get; set; }

    [EmailAddress]
    public string Email { get; set; }
    public string Password { get; set; }  
}



public class StudyLevelStudentsDto
{
    public int Id { get; set; }
    public string Level { get; set; } = null!;
    public List<StudentInLevelDto> Students { get; set; } = new();
}

public class StudentInLevelDto
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string? Photo { get; set; }

}
public class AllStudentDto
{
    public int StudentId { get; set; }
    public string Name { get; set; } = null!;
    public string? Photo { get; set; }

    public int? ParentId { get; set; }

}

public class CoursesAndStudentsEnroole
{
    public string CourseName { get; set; }
    public int CourseId { get; set; }
    public List<StudentInLevelDto> Students { get; set; } = new();

}
public class StudyLevelStudentsToCoursesDto
{
    //public int Id { get; set; }
    public string Level { get; set; } = null!;
    public List<CoursesAndStudentsEnroole> coursesAndStudents { get; set; } = new();

}




public class StudentProfile
{
    //   public int Id { get; set; }

    public string? Last_educational_qualification { get; set; }
    public string? Medical_reports { get; set; }
    public string? Photo { get; set; }
    public string? Phone_Number { get; set; }
    public bool? IsDisabled { get; set; }
    public bool IsPayed { get; set; } = false; // Indicates if the student has paid their fees
    public string? Semester { get; set; } // The semester in which the student is enrolled
    public int? SemesterId { get; set; } 

    // Navigation properties
    public string Email { get; set; }
    public string Password { get; set; }
    public string FullName { get; set; }

    public DateOnly BirthDate { get; set; }
    //public string SSN { get; set; } // Social Security Number
    public string? Country { get; set; }
    //public string? Governorate { get; set; }
    public string? Gender { get; set; }

    public int? ParentId { get; set; }
    public string? ParentName { get; set; }

    public string? Plan { get; set; }

    public int? planId { get; set; }

    public string? StudyLevel { get; set; }

    public string? Stage { get; set; }

    // add School_Class
    public int? School_ClassId { get; set; }
    public string? school_Class { get; set; }



    //public ICollection<AllStudentExam> allStudentExams { get; set; } = [];
    // public ICollection<StudentCourse> StudentCourses { get; set; } = new List<StudentCourse>();
    // public ICollection<StudentAttendance> studentAttendances { get; set; } = new List<StudentAttendance>();


}


public class AddStudentToSchoolClassInOnlinPlanResponse
{
    public int countSuccess { get; set; } = 0;
    public int countFailed { get; set; } = 0;
    public List<string>? Errors { get; set; } = new List<string>();
}
public class AddStudentToSchoolClass
{
    public List<StudentData> studentDatas { get; set; } = new List<StudentData>();
    public int SchoolClassId { get; set; }
}
public class StudentData
{
    public int Id { get; set; }
    public string Name { get; set; }
}
public class AddStudentToTeacherInPlanResponse
{
    public int countSuccess { get; set; } = 0;
    public int countFailed { get; set; } = 0;
    public List<string>? Errors { get; set; } = new List<string>();
}
// Request and Response classes
public class AddStudentToTeacherRequest
{
    public List<StudentData> studentDatas { get; set; } = new List<StudentData>();
    public int TeacherId { get; set; }
    public int courseId { get; set; }
}
// creare StudyLevelAndSemesterDto
public class StudyLevelAndSemesterDto
{
    public int? StudyLevelId { get; set; }
    public string? StudyLevel { get; set; } = null!;
    public string? Semester { get; set; } = null!;
    public int? SemesterId { get; set; }
}