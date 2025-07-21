using System.ComponentModel.DataAnnotations;

namespace Education_Platform.Entity.User;

public class UserRefreshToken
{
    [Required]
    public string Token { get; set; }
    [Required]
    public string RefrehToken { get; set; }

}