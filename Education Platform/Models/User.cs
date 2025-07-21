using Microsoft.AspNetCore.Identity;

namespace Education_Platform.Models;

public class User : IdentityUser
{
    public string Email { get; set; }
    public string Password { get; set; }

    // Navigation properties
    public virtual Student? Student { get; set; }
    public virtual Teacher? Teacher { get; set; }
    public virtual Parent? Parent { get; set; }
    public virtual Admin? Admin { get; set; }

    public virtual ICollection<RefreshToken> RefreshTokens { get; set; } = [];

}
