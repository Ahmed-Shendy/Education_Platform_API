namespace Education_Platform.Entity.ContactUs;

// add get user Problem class

public class GetUserProblem
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public string Problem { get; set; } = null!;
    public string? Response { get; set; }
}
