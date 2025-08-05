namespace Education_Platform.Entity.Student;

public class updateStudentApplicationForm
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

    [Required]
    public int studentId { get; set; }

    public string Gender { get; set; }
    [Required]
    public string Country { get; set; }
    [Required]
    public string Governorate { get; set; }
    public string? Phone_Number { get; set; }
    public IFormFile? Last_educational { get; set; }
    public IFormFile? Medical_reportsFile { get; set; }
    public IFormFile? PhotoPath { get; set; }
    [Required]
    public string SSN { get; set; }
    [EmailAddress]
    public string Email { get; set; }
    public string Password { get; set; }
}
