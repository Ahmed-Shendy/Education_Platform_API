namespace Education_Platform.Entity.ContactUs;

public class GetUserProblemByAdmin
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public string Problem { get; set; } = null!;
    public string? Response { get; set; }
    public string userName { get; set; } = null!;
    public string userEmail { get; set; } = null!;
    public string? Photo { get; set; } = null!;
}
