namespace Education_Platform.Entity.ContactUs;

// add problem response class

public class UserProblemResponse
{

    [Required]
    public int Id { get; set; }
    
    [Required]
    public string Response { get; set; } 
    [Required]
    public string Email { get; set; } 
}
