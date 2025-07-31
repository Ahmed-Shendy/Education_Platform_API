using System.ComponentModel.DataAnnotations;

namespace Education_Platform.Entity.Teacher;

public class CreateTeacher
{
    [Required]
    public string FirstName { get; set; }
    [Required]
    public string SecondName { get; set; }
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
