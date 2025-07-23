using Education_Platform.Entity.Parent;
using System.ComponentModel.DataAnnotations;

namespace Education_Platform.Entity.Admin;

public class CreateAdmin
{
    [Required]
    public string Name { get; set; }

    public string? Phone { get; set; }

    public string? Job { get; set; }

    [Required]
    [EmailAddress]
    public string Email { get; set; }

    [Required]
    public string Password { get; set; }

}




