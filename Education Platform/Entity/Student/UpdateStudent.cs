using System.ComponentModel.DataAnnotations;

namespace Education_Platform.Entity.Student;

public class UpdateStudent
{
    [Required]
    public string FirstName { get; set; }
    [Required]
    public string SecondName { get; set; }
    public string? ThirdName { get; set; }
    [Required]
    public string Country { get; set; }
    [Required]
    public string Governorate { get; set; }
    public IFormFile? PhotoPath { get; set; }
    [EmailAddress]
    public string Email { get; set; }
    public string Password { get; set; }  
    public int Id { get; set; }
}

public class StudentInfo
{
    [Required]
    public string FirstName { get; set; }
    [Required]
    public string SecondName { get; set; }
    public string? ThirdName { get; set; }
    [Required]
    public string Country { get; set; }
    [Required]
    public string Governorate { get; set; }
    [EmailAddress]
    public string Email { get; set; }
    public string Password { get; set; }
}

