using Education_Platform.Entity.Common;
using Education_Platform.Entity.Student;
using Education_Platform.Settings;
using System.ComponentModel.DataAnnotations;

namespace Education_Platform.Entity.Parent;

public class CreateParent
{
    [Required]
    public string Name { get; set; }

    [Required]
    public string SSN { get; set; }

    [Required]
    public string Address { get; set; }

    [Required]
    [EmailAddress]
    public string Email { get; set; }

    [Required]
    public string Password { get; set; }

    public List<string> AllPhones { get; set; } = [];
    public List<ParentJobDto>? Jobs { get; set; } = [];
}


