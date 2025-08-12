namespace Education_Platform.Entity.Student;

public class StudentApplicationForm
{
    [Required]
    public string FirstName { get; set; }
    [Required]
    public string SecondName { get; set; }
    public string? ThirdName { get; set; }
    public DateOnly BirthDate { get; set; }

    public int? StageId { get; set; }
    public string StageName { get; set; }
    public int? ParentId { get; set; }
    public int? StudyLevelId { get; set; }

    public string StudyLevelName { get; set; }

    public string Gender { get; set; }

    public string Country { get; set; }

    public string Governorate { get; set; }
    public string? Phone_Number { get; set; }
    public string? Last_educational_qualifications { get; set; }
    public string? Medical_report { get; set; }

  
    public string? PhotoPath { get; set; }

    public string SSN { get; set; }
  
    public string Email { get; set; }
    public string Password { get; set; }
}
