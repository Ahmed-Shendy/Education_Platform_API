using Education_Platform.Entity.Shared;
using System.ComponentModel.DataAnnotations;

namespace Education_Platform.Entity.Teacher;

public class CreateTeacher
{
    [Required]
    public string FirstName { get; set; }
    [Required]
    public string SecondName { get; set; }
    [Required]
    public string ThirdName { get; set; }
    public DateOnly BirthDate { get; set; }
    public string SSN { get; set; } // Social Security Number
    public IFormFile PhotoPath { get; set; }
    public string Gender { get; set; }
    [EmailAddress]
    public string Email { get; set; }
    public string Password { get; set; }
    public string Status { get; set; }
    public IFormFile BirthCertificate { get; set; }
    public IFormFile CVPath { get; set; }
    public string Employer { get; set; }
    public List<string> Phones { get; set; } = [];

}



public class TeacherProfile
{
    public string Email { get; set; }
    public string Password { get; set; }
    public string FullName { get; set; }
    public bool IsActive { get; set; }

    public DateOnly? BirthDate { get; set; }
    public string SSN { get; set; } // Social Security Number
    public string? Country { get; set; }
    public string? Governorate { get; set; }
    public string? Photo { get; set; }
    public string? Gender { get; set; }
    public string Status { get; set; }
    public string BirthCertificate { get; set; }
    public string CV { get; set; }
    public string Employer { get; set; }
    
   // public Teacher_Discount_Code? teacher_Discount_Code { get; set; } // Navigation property to the discount code created by the teacher 
    public ICollection<string> TeacherPhones { get; set; } = new List<string>();
   // public ICollection<TeacherStudyLvelandClasses> teaherAndSchoolClasses { get; set; } = new List<TeacherStudyLvelandClasses>();
   // public ICollection<TeacherCoursesRecourded> RecourdedsCourses { get; set; } = new List<TeacherCoursesRecourded>();

}

public class TeacherCoursesInStudyLevel
{
    public string StudyLevel { get; set; } 
    public List<TeacherCoursesInSemester> teacherCoursesInSemesters { get; set; } = new List<TeacherCoursesInSemester>();
}
public class TeacherCoursesInSemester
{
    public string SemesterName { get; set; }
    public List<TeacherCoursesRecourded> teacherCourses { get; set; } = new List<TeacherCoursesRecourded>();
}


public class TeacherCoursesRecourded
{
    public int CourseId { get; set; }
    public string CourseName { get; set; }
    public DateOnly StartAcademicYear { get; set; }
    public  DateOnly EndAcademicYear { get; set; }

    public List<string> Plan { get; set; } = new List<string>();
}

public class TeacherStudyLvelandClasses
{
    public int studyLevelId { get; set; }
    public string levelName { get; set; }
    public ICollection<Display_School_Class> _School_Classes { get; set; } = new List<Display_School_Class>();


}
public class Teacher_Discount_Code
{
    public string? discount_Code { get; set; } // Navigation property to the discount code created by the teacher
    public bool? IsActive { get; set; }  // Indicates if the discount code is currently active
    public decimal? Profit_Percentage { get; set; } = 0.0m; // Percentage of profit from the discount code
    public int? Current_Uses { get; set; } = 0; // Current number of times this code has been used

    public decimal? total_Profit { get; set; } = 0.0m; // Total profit generated from this discount code
}


public class StartLec
{
    [Required]
    public int LecId { get; set; }

    [Required]
    public string LectureLink { get; set; } // Link to the lecture video or resource

}

public class AddTeacherToCourse
{
    [Required]
    public int courseId { get; set; }

    [Required]
    public int TeacherId { get; set; }

}

public class TeacherClassesDto
{
    public string StudyLevel { get; set; } = string.Empty;
    public List<ClassDetailsDto> Classes { get; set; } = new();
    public List<CourseDetailsDto> Courses { get; set; } = new();
}

public class ClassDetailsDto
{
    public int ClassId { get; set; }
    public string ClassName { get; set; } = string.Empty;
    public List<StudentDetailsDto> Students { get; set; } = new();
}

public class CourseDetailsDto
{
    public int CourseId { get; set; }
    public string CourseName { get; set; } = string.Empty;
}

public class StudentDetailsDto
{
    //public int StudentId { get; set; }
    public string StudentName { get; set; } = string.Empty;
    // public string? Photo { get; set; }
}
