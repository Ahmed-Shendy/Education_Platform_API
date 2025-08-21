namespace Education_Platform.Entity.Parent;

public class uploadParentFile
{
    [Required]
    public IFormFile ProofEmploymentFile { get; set; }
    [Required]
    public int Parentid { get; set; }
    [Required]
    public int JobDiscountId { get; set; } // Foreign key to JobDiscount
    [Required]
    public string JobDiscountName { get; set; }


}

public class ParentJobDiscountRequestDto
{
    public int ParentId { get; set; }
    public string ParentName { get; set; }
    public string? ProofFile { get; set; }
    public int? JobDiscountId { get; set; }

    public string? JobDiscountName { get; set; }
}