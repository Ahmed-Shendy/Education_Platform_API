using Education_Platform.Entity.Parent;
using System.ComponentModel.DataAnnotations;

namespace Education_Platform.Entity.Admin;

public class CreateAdmin
{
    [Required]
    public string FirstName { get; set; }
    [Required]
    public string SecondName { get; set; }
    public string? ThirdName { get; set; }

    public string? Phone { get; set; }

    public string? Job { get; set; }

    [Required]
    public DateOnly BirthDate { get; set; }


    [Required]
    public string SSN { get; set; } // Social Security Number


    [Required]
    [EmailAddress]
    public string Email { get; set; }

    [Required]
    public string Password { get; set; }

}




