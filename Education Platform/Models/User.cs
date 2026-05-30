using Microsoft.AspNetCore.Identity;

namespace Education_Platform.Models;

public class User : IdentityUser
{
    public string Email { get; set; }
    public string Password { get; set; }
    public string FirstName { get; set; }
    public string SecondName { get; set; }
    public string? ThirdName { get; set; }

    public DateOnly? BirthDate { get; set; }
    public string? SSN { get; set; } // Social Security Number

    public string? Country { get; set; }
    public string? Governorate { get; set; }
    public string? Photo { get; set; }
    public string? Gender { get; set; }
    public string? ConfirmCode { get; set; }
    public DateTime? ConfirmCodeExpiresAt { get; set; }
    public Int16? TryCounter { get; set; } = (short)0;


    // Navigation properties
    public virtual Student? Student { get; set; }
    public virtual Teacher? Teacher { get; set; }
    public virtual Parent? Parent { get; set; }
    public virtual Admin? Admin { get; set; }


    public virtual ICollection<RefreshToken> RefreshTokens { get; set; } = [];
    public virtual ICollection<ContactUs> ContactUs { get; set; } = new List<ContactUs>();


}
