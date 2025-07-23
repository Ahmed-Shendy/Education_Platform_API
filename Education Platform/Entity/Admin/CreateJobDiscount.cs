namespace Education_Platform.Entity.Admin;

// Add CreateJobDiscount
public class CreateJobDiscount
{
    [Required]
    public string Job { get; set; } 
    [Required]
    public decimal Discount { get; set; }
    [Required]
    public int Mex_Students { get; set; }
}




