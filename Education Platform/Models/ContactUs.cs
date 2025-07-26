using System.ComponentModel.DataAnnotations.Schema;

namespace Education_Platform.Models;

public class ContactUs
{
    public int Id { get; set; }

    public string UserId { get; set; }

    public User User { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool IsResolved { get; set; } = false;

    [Column(TypeName = "nvarchar(max)")]
    public string Problem { get; set; } = null!;
    [Column(TypeName = "nvarchar(max)")]
    public string? Response { get; set; }
}

