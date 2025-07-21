using System.ComponentModel.DataAnnotations;

namespace Education_Platform.Entity.Teacher;

public class UpdateTeacher
{
    public int Id { get; set; }
    public string Name { get; set; }

    public string Address { get; set; }
    public IFormFile? PhotoPath { get; set; }
    [EmailAddress]
    public string Email { get; set; }
    public string Password { get; set; }
    public string Status { get; set; }
    public IFormFile? CVPath { get; set; }
    public string Employer { get; set; }
    public List<string>? Phones { get; set; } = new List<string>();
}
