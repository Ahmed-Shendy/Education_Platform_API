using Education_Platform.Entity.Common;
using Education_Platform.Entity.Student;
using Education_Platform.Settings;
using System.ComponentModel.DataAnnotations;

namespace Education_Platform.Entity.Parent;

public class CreateParent
{
    [Required]
    public string FirstName { get; set; }
    [Required]
    public string SecondName { get; set; }
    public string? ThirdName { get; set; }

    [Required]
    public string SSN { get; set; }

    [Required]
    public string Country { get; set; }
    [Required]
    public string Governorate { get; set; }

    [Required]
    [EmailAddress]
    public string Email { get; set; }

    [Required]
    public string Password { get; set; }

    public List<string> AllPhones { get; set; } = [];
    public List<ParentJobDto>? Jobs { get; set; } = [];
}


