using System.ComponentModel.DataAnnotations;

namespace Education_Platform.Entity.Parent;

public class UpdateParent
{
    public int Id { get; set; }

    [Required]
    public string Name { get; set; }

    [Required]
    public string Address { get; set; }

    [Required]
    [EmailAddress]
    public string Email { get; set; }

    public string Password { get; set; }

    public List<string>? AllPhones { get; set; } = [];
    public List<ParentJobDto>? Jobs { get; set; } = new();
}
