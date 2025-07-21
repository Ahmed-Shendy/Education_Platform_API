using Microsoft.AspNetCore.Identity;

namespace Education_Platform.Models;

public class UserRole : IdentityRole
{
    public bool IsDefault { get; set; }
    public bool IsDeleted { get; set; }
}
