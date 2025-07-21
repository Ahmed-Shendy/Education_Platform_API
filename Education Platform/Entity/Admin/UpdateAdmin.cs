using System.ComponentModel.DataAnnotations;

namespace Education_Platform.Entity.Admin;

public class UpdateAdmin
{
    public int Id { get; set; }

    [Required]
    public string Name { get; set; }

    public string? Phone { get; set; }
    public string? Job { get; set; }

    [Required]
    [EmailAddress]
    public string Email { get; set; }

    public string? Password { get; set; }
}
