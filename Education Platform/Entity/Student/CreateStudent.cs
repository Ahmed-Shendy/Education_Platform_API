using Education_Platform.Settings;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using ValidationResult = FluentValidation.Results.ValidationResult;
namespace Education_Platform.Entity.Student;

public class CreateStudent
{
    public string Name { get; set; }
    public DateOnly BirthDate { get; set; }
    public string Gender { get; set; }
    public string Address { get; set; }
    public string Phone_Number { get; set; }
    public IFormFile Last_educational_qualifications { get; set; }

    //public IFormFile Medical_reports { get; set; }
    // public string ParentName { get; set; }
    // public string ParentPhone { get; set; }
    // public string ParentEmail { get; set; }

    // public string ParentAddress { get; set; }
    [Required]
    public IFormFile PhotoPath { get; set; }
    [Required]
    public string SSN { get; set; }
    [EmailAddress]
    public string Email { get; set; }
    public string Password { get; set; }  
}

