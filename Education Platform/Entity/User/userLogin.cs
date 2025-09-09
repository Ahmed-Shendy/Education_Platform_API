using System.ComponentModel.DataAnnotations;

namespace Education_Platform.Entity.User;

public class userLogin
{

    [Required]
    [EmailAddress]
    public string Email { get; set; }
    [Required]
    [StringLength(50, MinimumLength = 8, ErrorMessage = "Password must be at least 8 to 50 characters long")]
    public string Password { get; set; }
}

public class  UserLogout
{
    [Required]
    public string UserId { get; set; }
    [Required]
    public string RefToken { get; set; }

}