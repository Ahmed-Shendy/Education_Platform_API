namespace Education_Platform.Models;

public class AdminRoles
{
    public string AdminId { get; set; }
    public int RoleId { get; set; }
    public Admin Admin { set; get; }
    public Roles Roles { set; get; }
}
