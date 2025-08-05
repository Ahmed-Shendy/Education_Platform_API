namespace Education_Platform.Entity.Student;

public class StudentApplicationForm
{
    [Required]
    public string FirstName { get; set; }
    [Required]
    public string SecondName { get; set; }
    public string? ThirdName { get; set; }
    public DateOnly BirthDate { get; set; }

    [Required]
    public int? StageId { get; set; }
    [Required]
    public int? StudyLevelId { get; set; }

    public string Gender { get; set; }
    [Required]
    public string Country { get; set; }
    [Required]
    public string Governorate { get; set; }
    public string? Phone_Number { get; set; }
    public string? Last_educational_qualifications { get; set; }
    public string? Medical_report { get; set; }

    [Required]
    public string? PhotoPath { get; set; }
    [Required]
    public string SSN { get; set; }
    [EmailAddress]
    public string Email { get; set; }
    public string Password { get; set; }
}
