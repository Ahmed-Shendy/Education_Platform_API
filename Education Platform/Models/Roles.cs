namespace Education_Platform.Models;

public class Roles
{
    public int Id { get; set; }
    public string Name { get; set; }
    public ICollection<AdminRoles> AdminRoles { get; set; } = [];

}
