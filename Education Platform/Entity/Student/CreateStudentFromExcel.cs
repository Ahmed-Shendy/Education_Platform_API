namespace Education_Platform.Entity.Student;

public class CreateStudentFromExcel
{
    [Required]
    public string FirstName { get; set; }
    [Required]
    public string SecondName { get; set; }
    public string? ThirdName { get; set; }
    public DateOnly BirthDate { get; set; }
    public string Gender { get; set; }
    [Required]
    public string Country { get; set; }
    [Required]
    public string Governorate { get; set; }
    public string Phone_Number { get; set; }

    [Required]
    public int StageId { get; set; }
    [Required]
    public int StudyLevelId { get; set; }
    [Required]
    public int SemesterId { get; set; } = 1; // The semester in which the student is being enrolled

    [Required]
    public string SSN { get; set; }
    [EmailAddress]
    [Required]
    public string Email { get; set; }
    public string Password { get; set; }
}
