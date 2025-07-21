using System.ComponentModel.DataAnnotations;

namespace Education_Platform.Entity.Student;

public class UpdateStudent
{
    public string Name { get; set; }
    public string Address { get; set; }
    [Required]
    public IFormFile PhotoPath { get; set; }
    [EmailAddress]
    public string Email { get; set; }
    public string Password { get; set; }  
    public int Id { get; set; }
}
