namespace Education_Platform.Models;

public class Admin
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string? Phone { get; set; }
    public string? Job { get; set; }
    public string? UserId { get; set; }
    public User? User { get; set; }

    public ICollection<AdminRoles>? AdminRoles { get; set; } = [];
}
