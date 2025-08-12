namespace Education_Platform.Entity.Parent;

public class uploadParentFile
{
    [Required]
    public IFormFile ProofEmploymentFile { get; set; }
    [Required]
    public int id { get; set; }

}

public class ParentJobDiscountRequestDto
{
    public int ParentId { get; set; }
    public string ParentName { get; set; }
    public string? ProofFile { get; set; }
}