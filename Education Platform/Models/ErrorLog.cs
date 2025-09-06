namespace Education_Platform.Models;

public class ErrorLog
{
    //[Key]
    //[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Required]
    public string Message { get; set; }

    public string? StackTrace { get; set; }

    [Required]
    public string Source { get; set; }

    public string? ExceptionType { get; set; }

    public int? StatusCode { get; set; }

    public string? RequestPath { get; set; }

    public string? RequestMethod { get; set; }

    public string? UserEmail { get; set; }

    public string? UserIp { get; set; }

    public DateTime OccurredAt { get; set; } = DateTime.UtcNow;

    public string? AdditionalData { get; set; }
}
