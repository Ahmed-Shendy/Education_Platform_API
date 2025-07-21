using System.ComponentModel.DataAnnotations;

namespace Education_Platform.Entity.Teacher;

public class CreateTeacher
{
    public string Name { get; set; }
    public DateOnly BirthDate { get; set; }
    public string SSN { get; set; } // Social Security Number
    public string Address { get; set; }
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
