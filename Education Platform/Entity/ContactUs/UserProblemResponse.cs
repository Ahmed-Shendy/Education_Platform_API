namespace Education_Platform.Entity.ContactUs;

// add problem response class

public class UserProblemResponse
{
    public int Id { get; set; }
    public string Response { get; set; } = null!;
    public string Email { get; set; } = null!;
}
