using System.ComponentModel.DataAnnotations;

namespace Education_Platform.Entity.Student;

public class CreateStudentForDisabled
{
    [Required]
    public string FirstName { get; set; }
    [Required]
    public string SecondName { get; set; }
    public string? ThirdName { get; set; }
    public DateOnly BirthDate { get; set; }
    public string Gender { get; set; }
    [Required]
    public int StageId { get; set; }
    [Required]
    public int StudyLevelId { get; set; }
    [Required]
    public int semesterId { get; set; } // The semester in which the student is being enrolled
    
    [Required]

    public int ParentId { get; set; }

    [Required]
    public string Country { get; set; }
    [Required]
    public string Governorate { get; set; }
    public string Phone_Number { get; set; }
    public IFormFile? Last_educational_qualifications { get; set; }
    public IFormFile Medical_reports { get; set; }
    // public string ParentName { get; set; }
    // public string ParentPhone { get; set; }
    // public string ParentEmail { get; set; }

    // public string ParentAddress { get; set; }
    [Required]
    public IFormFile? PhotoPath { get; set; }
    [Required]
    public string SSN { get; set; }
    [EmailAddress]
    public string Email { get; set; }
    public string Password { get; set; }  
}
