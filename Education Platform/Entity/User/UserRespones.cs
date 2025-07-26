namespace Education_Platform.Entity.User;

public class UserRespones
{

    public string Name { get; set; } = null!;
    public string userid { get; set; } = null!;
    public string? Photo { get; set; } = null!;
    public int Id { get; set; }
    public List<string> Roles { get; set; } = [] ;
    public string Email { get; set; } = null!;
    public string Token { get; set; }
    public int ExpiresIn { get; set; }
    public string RefreshToken { get; set; }
    public DateTime RefreshTokenExpiretion { get; set; }
}
