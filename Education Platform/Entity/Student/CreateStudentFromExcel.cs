namespace Education_Platform.Entity.Student;

public class CreateStudentFromExcel
{
    public string Name { get; set; }
    public DateOnly BirthDate { get; set; }
    public string Gender { get; set; }
    public string Address { get; set; }
    public string Phone_Number { get; set; }

    [Required]
    public string SSN { get; set; }
    [EmailAddress]
    public string Email { get; set; }
    public string Password { get; set; }
}
