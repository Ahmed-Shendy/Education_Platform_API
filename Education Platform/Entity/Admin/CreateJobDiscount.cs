namespace Education_Platform.Entity.Admin;

// Add CreateJobDiscount
public class CreateJobDiscount
{
    [Required]
    public string Job { get; set; }
    [Range(0, 1, ErrorMessage = "Discount percentage must be between 0 and 1.")]
    [Required]
    public decimal Discount { get; set; }
    [Required]
    public int Mex_Students { get; set; }
}




