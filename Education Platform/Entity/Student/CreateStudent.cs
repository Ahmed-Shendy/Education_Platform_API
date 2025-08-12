using Education_Platform.Settings;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using ValidationResult = FluentValidation.Results.ValidationResult;
namespace Education_Platform.Entity.Student;

public class CreateStudent
{
    [Required]
    public string FirstName { get; set; }
    [Required]
    public string SecondName { get; set; }
    public string? ThirdName { get; set; }
    public DateOnly BirthDate { get; set; }

    [Required]
    public int StageId { get; set; }
    [Required]
    public int StudyLevelId { get; set; }

    [Required]
    public int ParentId { get; set; }

    public string Gender { get; set; }
    [Required]
    public string Country { get; set; }
    [Required]
    public string Governorate { get; set; }
    public string? Phone_Number { get; set; }
    public IFormFile? Last_educational_qualifications { get; set; }
    [Required]
    public IFormFile PhotoPath { get; set; }
    [Required]
    public string SSN { get; set; }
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

public class CoursesAndStudentsEnroole
{
    public string CourseName { get; set; }
    public int CourseId { get; set; }
    public List<StudentInLevelDto> Students { get; set; } = new();

}
public class StudyLevelStudentsToCoursesDto
{
    public int Id { get; set; }
    public string Level { get; set; } = null!;
    public List<CoursesAndStudentsEnroole> coursesAndStudents { get; set; } = new();

}